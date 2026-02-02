using System.CodeDom.Compiler;
using System.Diagnostics;
using BillingMaharashtraAutos.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGeneration;
using QRCoder;
using SkiaSharp;
using SkiaSharp.QrCode;
using QRCodeGenerator = SkiaSharp.QrCode.QRCodeGenerator;


namespace BillingMaharashtraAutos.Controllers
{
    public class HomeController : Controller
    {
        public BillDbContext BillDbContext { get; }

        //private readonly ILogger<HomeController> _logger;

        //public HomeController(ILogger<HomeController> logger)
        //{
        //    _logger = logger;
        //}
        public HomeController(BillDbContext billDbContext)
        {
            BillDbContext = billDbContext;
        }

        public IActionResult Index()
        {
            return RedirectToAction("Create");
        }
        [HttpGet]
        public IActionResult Create ()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Bill bill)
        {
            bill.Date = DateTime.Today;
           
            bill.TotalAmount = bill.Commission + bill.DecidedAmount + bill.TransferCharges;
            BillDbContext.Bills.Add(bill);
            BillDbContext.SaveChanges();
            return RedirectToAction("Print", new { id = bill.ReceiptNumber});
        }
        
        public IActionResult Print(int id)
        {
            var receipt = BillDbContext.Bills.Where(x => x.ReceiptNumber == id).FirstOrDefault();
            if (receipt == null)
            {
                return NotFound();
            }
            try
            {
                // 1. Compose QR content
                string qrContent = $"पावती क्र.: {receipt.ReceiptNumber}\n" +
                                   $"तारीख: {receipt.Date:dd-MM-yyyy}\n" +
                                   $"खरेदीदार: {receipt.BuyerName}\n" +
                                   $"वाहन नं.: {receipt.VehicleNumber}\n" +
                                   $"रक्कम: ₹{receipt.TotalAmount:N2}";

                Console.WriteLine("QR Content: " + qrContent);

                // 2. Generate QR code
                var generator = new QRCodeGenerator();
                var qr = generator.CreateQrCode(qrContent, ECCLevel.M);

                if (qr?.ModuleMatrix == null || qr.ModuleMatrix.Count == 0)
                    throw new Exception("QR code matrix is empty or null.");

                var info = new SKImageInfo(256, 256);
                using var surface = SKSurface.Create(info);
                var canvas = surface.Canvas;

                canvas.Clear(SKColors.White);

                using var paint = new SKPaint
                {
                    Color = SKColors.Black,
                    Style = SKPaintStyle.Fill,
                    IsAntialias = true
                };

                int moduleCount = qr.ModuleMatrix.Count;
                float scale = moduleCount > 0 ? info.Width / (float)moduleCount : 1;

                for (int y = 0; y < moduleCount; y++)
                {
                    for (int x = 0; x < qr.ModuleMatrix[y].Count; x++)
                    {
                        if (qr.ModuleMatrix[y][x])
                        {
                            canvas.DrawRect(x * scale, y * scale, scale, scale, paint);
                        }
                    }
                }

                using var image = surface.Snapshot();
                using var data = image.Encode(SKEncodedImageFormat.Png, 100);
                using var stream = new MemoryStream();
                data.SaveTo(stream);

                string base64 = Convert.ToBase64String(stream.ToArray());
                ViewBag.QRCodeImage = "data:image/png;base64," + base64;
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "QR code generation failed: " + ex.Message;
                Console.WriteLine("QR Error: " + ex.Message);
            }

            return View(receipt);
         
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
