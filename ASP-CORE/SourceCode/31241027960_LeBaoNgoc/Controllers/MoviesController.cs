
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using _31241027960_LeBaoNgoc.Data;
using _31241027960_LeBaoNgoc.Models;
using _31241027960_LeBaoNgoc.Extension;

namespace _31241027960_LeBaoNgoc.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public MoviesController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IConfiguration config)
        {
            _context = context;
            _env = env;
            _config = config;
        }

        // Lưu ảnh vào wwwroot/images
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new Exception("Bạn chưa chọn file ảnh.");
            }

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();

            var allowedExtensions = new[]
            {
                ".jpg", ".jpeg", ".png", ".gif", ".webp"
            };

            if (!allowedExtensions.Contains(ext))
            {
                throw new Exception("Định dạng ảnh không hợp lệ.");
            }

            var folder = Path.Combine(_env.WebRootPath, "images");

            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;

            var filePath = Path.Combine(folder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return "/images/" + fileName;
        }

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var movies = _context.Movies.Include(m => m.GenreObj);

            return View(await movies.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name");

            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    movie.PicturePath = await SaveImageAsync(movie.PictureUpload);

                    _context.Add(movie);

                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(
                        "PictureUpload",
                        "Lỗi tải ảnh: " + ex.Message);
                }
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres,
                "ID",
                "Name",
                movie.GenreID);

            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres, "ID", "Name", movie.GenreID);

            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingMovie = await _context.Movies.FindAsync(id);

                    if (existingMovie == null)
                    {
                        return NotFound();
                    }

                    existingMovie.Title = movie.Title;
                    existingMovie.Summary = movie.Summary;
                    existingMovie.ReleaseDate = movie.ReleaseDate;
                    existingMovie.Genre = movie.Genre;
                    existingMovie.GenreID = movie.GenreID;
                    existingMovie.Price = movie.Price;
                    existingMovie.Rated = movie.Rated;

                    if (movie.PictureUpload != null &&
                        movie.PictureUpload.Length > 0)
                    {
                        existingMovie.PicturePath =
                            await SaveImageAsync(movie.PictureUpload);
                    }

                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(
                        "PictureUpload",
                        "Lỗi cập nhật ảnh: " + ex.Message);
                }
            }

            ViewData["GenreID"] = new SelectList(
                _context.Genres,
                "ID",
                "Name",
                movie.GenreID);

            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Thêm phim vào giỏ hàng
        public ActionResult AddToCart(int id)
        {
            var movie = _context.Movies
                .Where(x => x.ID == id)
                .FirstOrDefault();

            if (movie == null)
            {
                return RedirectToAction("Index");
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .Where(x => x.MaMovie == id)
                .FirstOrDefault();

            if (chiTietHoaDon == null)
            {
                chiTietHoaDon = new ChiTietHoaDon();

                chiTietHoaDon.MaMovie = id;
                chiTietHoaDon.MovieObj = movie;
                chiTietHoaDon.SoLuong = 1;

                hoaDon.ChiTietHoaDons.Add(chiTietHoaDon);
            }
            else
            {
                chiTietHoaDon.SoLuong++;
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View(hoaDon);
        }

        // Xóa phim khỏi giỏ hàng
        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            var chiTietHoaDon = hoaDon.ChiTietHoaDons
                .Where(x => x.MaMovie == maMovies)
                .FirstOrDefault();

            if (chiTietHoaDon != null)
            {
                hoaDon.ChiTietHoaDons.Remove(chiTietHoaDon);
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons
                .Sum(x => x.SoLuong * x.MovieObj.Price);

            HttpContext.Session.Set<HoaDon>("HoaDon", hoaDon);

            return View("AddToCart", hoaDon);
        }

        // GET: Movies/Checkout
        public ActionResult Checkout()
        {
            return View(new ShippingDetail());
        }

        // POST: Movies/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Checkout(ShippingDetail detail)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");

            if (hoaDon.ChiTietHoaDons.Count == 0)
            {
                ModelState.AddModelError(
                    "",
                    "Sorry, your cart is empty!");
            }

            if (ModelState.IsValid)
            {
                // Lưu đơn hàng vào CSDL trên Somee
                var order = new HoaDon
                {
                    NgayLap = DateTime.Now,
                    TongTien = hoaDon.TongTien
                };

                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    order.ChiTietHoaDons.Add(
                        new ChiTietHoaDon
                        {
                            MaMovie = ct.MaMovie,
                            SoLuong = ct.SoLuong
                        });
                }

                _context.HoaDons.Add(order);
                _context.ShippingDetails.Add(detail);

                await _context.SaveChangesAsync();

                // Soạn nội dung email
                Func<string, string> enc =
                    System.Net.WebUtility.HtmlEncode;

                StringBuilder body = new StringBuilder()
                    .AppendLine("<p>A new order has been submitted</p><hr />")
                    .AppendLine("<p>Items:</p><ul>");

                foreach (var ct in hoaDon.ChiTietHoaDons)
                {
                    var subtotal = ct.MovieObj.Price * ct.SoLuong;

                    body.AppendLine(
                        $"<li>{ct.SoLuong} x {enc(ct.MovieObj.Title)} " +
                        $"(subtotal: {subtotal:N0})</li>");
                }

                body.AppendLine("</ul>")
                    .AppendLine(
                        $"<p>Total order value: {hoaDon.TongTien:N0}</p><hr />")
                    .AppendLine(
                        $"<p>Ship to:<br/>{enc(detail.Name)}<br/>" +
                        $"{enc(detail.Address)}<br/>{enc(detail.Mobile)}</p>");

                // Lấy thông tin Gmail từ appsettings.json
                var gmail = _config["Email:Address"] ?? "";
                var appPassword = _config["Email:AppPassword"] ?? "";

                // Gửi email xác nhận đơn hàng
                if (!string.IsNullOrWhiteSpace(gmail) &&
                    !string.IsNullOrWhiteSpace(appPassword))
                {
                    await EmailServiceNew.SendMailGoogleSmtp(
                        gmail,
                        detail.Email,
                        "New order submitted!",
                        body.ToString(),
                        gmail,
                        appPassword);
                }

                // Xóa giỏ hàng sau khi đặt hàng
                HttpContext.Session.Remove("HoaDon");

                return View("CheckoutCompleted");
            }

            return View(detail);
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}
