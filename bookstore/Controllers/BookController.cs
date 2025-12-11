
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using bookstore.Models;

namespace bookstore.Controllers
{
    public class BookController : Controller
    {
        private readonly string _conn = "Server=localhost;Database=bookstore;Uid=root;Pwd=;";

        // Prices for each book
        Dictionary<string, decimal> priceList = new Dictionary<string, decimal>()
        {
            { "The Great Gatsby", 120.00m },
            { "1984", 90.00m },
            { "To Kill a Mockingbird", 100.00m }
        };

        // GET: Book/OrderForm
        [HttpGet]
        public IActionResult OrderForm()
        {
            return View();
        }

        // POST: Book/SubmitBookOrder
        [HttpPost]
        public IActionResult SubmitBookOrder(string customerName, string bookTitle, int quantity)
        {
            if (!priceList.ContainsKey(bookTitle))
            {
                ViewBag.Message = "Invalid book selected.";
                return View("OrderForm");
            }

            decimal unitPrice = priceList[bookTitle];
            decimal total = unitPrice * quantity;

            using (var conn = new MySqlConnection(_conn))
            {
                conn.Open();
                string sql = @"INSERT INTO BookOrders 
                               (CustomerName, BookTitle, Quantity, UnitPrice, TotalPrice) 
                               VALUES (@name, @title, @qty, @unit, @total)";

                var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@name", customerName);
                cmd.Parameters.AddWithValue("@title", bookTitle);
                cmd.Parameters.AddWithValue("@qty", quantity);
                cmd.Parameters.AddWithValue("@unit", unitPrice);
                cmd.Parameters.AddWithValue("@total", total);

                cmd.ExecuteNonQuery();
            }

            ViewBag.Customer = customerName;
            ViewBag.Book = bookTitle;
            ViewBag.Qty = quantity;
            ViewBag.Unit = unitPrice;
            ViewBag.Total = total;

            return View("OrderConfirmation");
        }
        public IActionResult ViewOrders()
        {
            List<BookOrder> orders = new List<BookOrder>();

            using (var conn = new MySqlConnection(_conn))
            {
                conn.Open();

                string sql = "SELECT * FROM BookOrders ORDER BY OrderDate DESC";
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                MySqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    orders.Add(new BookOrder
                    {
                        OrderID = reader.GetInt32("OrderID"),
                        CustomerName = reader.GetString("CustomerName"),
                        BookTitle = reader.GetString("BookTitle"),
                        Quantity = reader.GetInt32("Quantity"),
                        UnitPrice = reader.GetDecimal("UnitPrice"),
                        TotalPrice = reader.GetDecimal("TotalPrice"),
                        OrderDate = reader.GetDateTime("OrderDate")
                    });
                }
            }

            return View(orders);
        }

    }
}
