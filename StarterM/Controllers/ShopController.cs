using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StarterM.Models;

namespace StarterM.Controllers
{
    public class ShopController(MyShopContext context) : BaseController
    {
        private readonly MyShopContext _context = context;

        public IActionResult Index()
        {
            var model = _context.Products.ToList();

            return View(model);
        }

        public IActionResult ProductDetail(int id)
        {

            var model = _context.Products.FirstOrDefault(p => p.Id == id);

            return View(model);
        }

        [HttpPost]
        [IsLogin]
        public IActionResult AddToCart(int pid, int amount)
        {
            if (this.IsLogin == false)
            {
                //還沒登入,踢到登入頁面
                return RedirectToAction("Login", "Account");
            }

            //登入就拿使者資訊跟畫面送回來的訊息組成cart
            Cart newCart = new Cart() { ProductId = pid, Amount = amount, MemberId = this.User.Id };

            //根據使用者ID與產品ID,取回購物車資訊
            Cart oldCart = _context.Carts.FirstOrDefault(x => x.ProductId == pid && x.MemberId == this.User.Id);

            if (oldCart == null)
            {
                //1.還沒加入,新增一筆資料
                _context.Carts.Add(newCart);
            }
            else
            {
                //2.有加入購物車了,拿回DB那筆資料,去疊加商品數量
                oldCart.Amount += amount;
            }

            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

        [IsLogin]
        public IActionResult Cart()
        {
            //查回登入使用者(this.user.id)的購物車資訊
            //搭配Include取回關聯的產品資料表內容
            var model = _context.Carts.Where(x => x.MemberId == this.User.Id).Include(x => x.Product).ToList();

            return View(model);

        }


        public IActionResult ChangeAmount(int id, int amount)
        {
            Cart cart = _context.Carts.FirstOrDefault(x => x.Id == id);

            cart.Amount += amount;

            if (cart.Amount <= 0)
            {
                _context.Carts.Remove(cart);
            }

            _context.SaveChanges();


            return RedirectToAction("Cart");
        }

        public IActionResult DeleteCart(int id)
        {
            Cart cart = _context.Carts.FirstOrDefault(x => x.Id == id);
            _context.Carts.Remove(cart);
            _context.SaveChanges();
            return RedirectToAction("Cart");

        }
    }
}
