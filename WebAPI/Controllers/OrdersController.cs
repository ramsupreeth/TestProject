using Microsoft.AspNetCore.Mvc;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private static readonly List<Customer> Customers = new()
        {
            new Customer { Id = 1, Name = "Alice Johnson", Email = "alice@example.com", City = "New York", RegistrationDate = new DateTime(2022, 1, 15) },
            new Customer { Id = 2, Name = "Bob Smith", Email = "bob@example.com", City = "Los Angeles", RegistrationDate = new DateTime(2022, 3, 20) },
            new Customer { Id = 3, Name = "Charlie Brown", Email = "charlie@example.com", City = "Chicago", RegistrationDate = new DateTime(2021, 6, 10) },
            new Customer { Id = 4, Name = "Diana Prince", Email = "diana@example.com", City = "New York", RegistrationDate = new DateTime(2023, 2, 5) },
            new Customer { Id = 5, Name = "Eve Adams", Email = "eve@example.com", City = "Miami", RegistrationDate = new DateTime(2022, 11, 30) }
        };

        private static readonly List<Order> Orders = new()
        {
            new Order
            {
                Id = 1,
                CustomerId = 1,
                OrderDate = new DateTime(2024, 1, 10),
                TotalAmount = 1250.50m,
                Status = "Delivered",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, ProductName = "Laptop", Quantity = 1, Price = 1200.00m },
                    new OrderItem { ProductId = 2, ProductName = "Mouse", Quantity = 2, Price = 25.25m }
                }
            },
            new Order
            {
                Id = 2,
                CustomerId = 2,
                OrderDate = new DateTime(2024, 1, 15),
                TotalAmount = 450.00m,
                Status = "Shipped",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 3, ProductName = "Keyboard", Quantity = 3, Price = 150.00m }
                }
            },
            new Order
            {
                Id = 3,
                CustomerId = 1,
                OrderDate = new DateTime(2024, 2, 1),
                TotalAmount = 89.99m,
                Status = "Delivered",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 4, ProductName = "USB Cable", Quantity = 5, Price = 17.998m }
                }
            },
            new Order
            {
                Id = 4,
                CustomerId = 3,
                OrderDate = new DateTime(2024, 2, 10),
                TotalAmount = 2500.00m,
                Status = "Processing",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 5, ProductName = "Monitor", Quantity = 2, Price = 1250.00m }
                }
            },
            new Order
            {
                Id = 5,
                CustomerId = 4,
                OrderDate = new DateTime(2024, 2, 15),
                TotalAmount = 750.00m,
                Status = "Delivered",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 6, ProductName = "Tablet", Quantity = 1, Price = 750.00m }
                }
            },
            new Order
            {
                Id = 6,
                CustomerId = 2,
                OrderDate = new DateTime(2024, 3, 1),
                TotalAmount = 125.50m,
                Status = "Cancelled",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 7, ProductName = "Headphones", Quantity = 2, Price = 62.75m }
                }
            },
            new Order
            {
                Id = 7,
                CustomerId = 5,
                OrderDate = new DateTime(2024, 3, 5),
                TotalAmount = 3200.00m,
                Status = "Shipped",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 1, ProductName = "Laptop", Quantity = 2, Price = 1200.00m },
                    new OrderItem { ProductId = 8, ProductName = "Printer", Quantity = 1, Price = 800.00m }
                }
            },
            new Order
            {
                Id = 8,
                CustomerId = 3,
                OrderDate = new DateTime(2024, 3, 10),
                TotalAmount = 199.99m,
                Status = "Delivered",
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductId = 9, ProductName = "Webcam", Quantity = 1, Price = 199.99m }
                }
            }
        };

        // LINQ Example 1: Join with GroupJoin - Orders with customer details
        [HttpGet("with-customers")]
        public IActionResult GetOrdersWithCustomers()
        {
            var ordersWithCustomers = Orders
                .Join(Customers,
                    order => order.CustomerId,
                    customer => customer.Id,
                    (order, customer) => new
                    {
                        OrderId = order.Id,
                        CustomerName = customer.Name,
                        customer.Email,
                        customer.City,
                        order.OrderDate,
                        order.TotalAmount,
                        order.Status,
                        ItemCount = order.Items.Count
                    })
                .OrderByDescending(o => o.OrderDate)
                .ToList();
            
            return Ok(ordersWithCustomers);
        }

        // LINQ Example 2: GroupJoin - Customers with their orders
        [HttpGet("customers-with-orders")]
        public IActionResult GetCustomersWithOrders()
        {
            var customersWithOrders = Customers
                .GroupJoin(Orders,
                    customer => customer.Id,
                    order => order.CustomerId,
                    (customer, orders) => new
                    {
                        customer.Name,
                        customer.Email,
                        customer.City,
                        OrderCount = orders.Count(),
                        TotalSpent = orders.Sum(o => o.TotalAmount),
                        Orders = orders.Select(o => new
                        {
                            o.Id,
                            o.OrderDate,
                            o.TotalAmount,
                            o.Status
                        }).ToList()
                    })
                .OrderByDescending(c => c.TotalSpent)
                .ToList();
            
            return Ok(customersWithOrders);
        }

        // LINQ Example 3: SelectMany - Flatten order items across all orders
        [HttpGet("all-items")]
        public IActionResult GetAllOrderItems()
        {
            var allItems = Orders
                .SelectMany(o => o.Items.Select(item => new
                {
                    OrderId = o.Id,
                    o.CustomerId,
                    o.OrderDate,
                    item.ProductName,
                    item.Quantity,
                    item.Price,
                    LineTotal = item.Quantity * item.Price
                }))
                .OrderBy(i => i.ProductName)
                .ToList();
            
            return Ok(allItems);
        }

        // LINQ Example 4: Complex GroupBy - Product sales summary
        [HttpGet("product-sales-summary")]
        public IActionResult GetProductSalesSummary()
        {
            var productSales = Orders
                .Where(o => o.Status != "Cancelled")
                .SelectMany(o => o.Items)
                .GroupBy(item => item.ProductName)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQuantitySold = g.Sum(i => i.Quantity),
                    TotalRevenue = g.Sum(i => i.Quantity * i.Price),
                    OrderCount = g.Count(),
                    AveragePrice = g.Average(i => i.Price)
                })
                .OrderByDescending(p => p.TotalRevenue)
                .ToList();
            
            return Ok(productSales);
        }

        // LINQ Example 5: Date-based filtering and grouping
        [HttpGet("by-month")]
        public IActionResult GetOrdersByMonth([FromQuery] int year = 2024)
        {
            var ordersByMonth = Orders
                .Where(o => o.OrderDate.Year == year)
                .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM"),
                    OrderCount = g.Count(),
                    TotalRevenue = g.Sum(o => o.TotalAmount),
                    AverageOrderValue = g.Average(o => o.TotalAmount),
                    StatusBreakdown = g.GroupBy(o => o.Status)
                        .Select(sg => new { Status = sg.Key, Count = sg.Count() })
                        .ToList()
                })
                .OrderBy(m => m.Year)
                .ThenBy(m => m.Month)
                .ToList();
            
            return Ok(ordersByMonth);
        }

        // LINQ Example 6: Top N customers
        [HttpGet("top-customers")]
        public IActionResult GetTopCustomers([FromQuery] int top = 3)
        {
            var topCustomers = Orders
                .Where(o => o.Status != "Cancelled")
                .GroupBy(o => o.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    OrderCount = g.Count(),
                    TotalSpent = g.Sum(o => o.TotalAmount),
                    AverageOrderValue = g.Average(o => o.TotalAmount),
                    FirstOrderDate = g.Min(o => o.OrderDate),
                    LastOrderDate = g.Max(o => o.OrderDate)
                })
                .Join(Customers,
                    stats => stats.CustomerId,
                    customer => customer.Id,
                    (stats, customer) => new
                    {
                        customer.Name,
                        customer.Email,
                        customer.City,
                        stats.OrderCount,
                        stats.TotalSpent,
                        stats.AverageOrderValue,
                        stats.FirstOrderDate,
                        stats.LastOrderDate
                    })
                .OrderByDescending(c => c.TotalSpent)
                .Take(top)
                .ToList();
            
            return Ok(topCustomers);
        }

        // LINQ Example 7: Order status distribution
        [HttpGet("status-distribution")]
        public IActionResult GetStatusDistribution()
        {
            var statusDistribution = Orders
                .GroupBy(o => o.Status)
                .Select(g => new
                {
                    Status = g.Key,
                    Count = g.Count(),
                    Percentage = Math.Round((double)g.Count() / Orders.Count * 100, 2),
                    TotalAmount = g.Sum(o => o.TotalAmount),
                    AverageAmount = Math.Round(g.Average(o => o.TotalAmount), 2)
                })
                .OrderByDescending(s => s.Count)
                .ToList();
            
            return Ok(new
            {
                TotalOrders = Orders.Count,
                Distribution = statusDistribution
            });
        }

        // LINQ Example 8: Customer city analysis
        [HttpGet("city-analysis")]
        public IActionResult GetCityAnalysis()
        {
            var cityAnalysis = Customers
                .GroupJoin(Orders,
                    customer => customer.Id,
                    order => order.CustomerId,
                    (customer, orders) => new { customer.City, Orders = orders })
                .GroupBy(x => x.City)
                .Select(g => new
                {
                    City = g.Key,
                    CustomerCount = g.Count(),
                    TotalOrders = g.Sum(x => x.Orders.Count()),
                    TotalRevenue = g.Sum(x => x.Orders.Sum(o => o.TotalAmount)),
                    AverageRevenuePerCustomer = g.Average(x => x.Orders.Sum(o => o.TotalAmount))
                })
                .OrderByDescending(c => c.TotalRevenue)
                .ToList();
            
            return Ok(cityAnalysis);
        }

        // LINQ Example 9: Recent orders with complex filtering
        [HttpGet("recent")]
        public IActionResult GetRecentOrders([FromQuery] int days = 30)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            var recentOrders = Orders
                .Where(o => o.OrderDate >= cutoffDate && o.Status != "Cancelled")
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new
                {
                    o.Id,
                    Customer = Customers.FirstOrDefault(c => c.Id == o.CustomerId)?.Name,
                    o.OrderDate,
                    DaysAgo = (DateTime.Now - o.OrderDate).Days,
                    o.TotalAmount,
                    o.Status,
                    ItemCount = o.Items.Count,
                    Items = o.Items.Select(i => new { i.ProductName, i.Quantity, i.Price }).ToList()
                })
                .ToList();
            
            return Ok(new
            {
                Days = days,
                OrderCount = recentOrders.Count,
                Orders = recentOrders
            });
        }

        // LINQ Example 10: Custom aggregate calculations
        [HttpGet("dashboard-stats")]
        public IActionResult GetDashboardStats()
        {
            var activeOrders = Orders.Where(o => o.Status != "Cancelled" && o.Status != "Delivered");
            var completedOrders = Orders.Where(o => o.Status == "Delivered");
            
            var stats = new
            {
                TotalOrders = Orders.Count,
                TotalRevenue = Orders.Where(o => o.Status != "Cancelled").Sum(o => o.TotalAmount),
                AverageOrderValue = Orders.Where(o => o.Status != "Cancelled").Average(o => o.TotalAmount),
                ActiveOrdersCount = activeOrders.Count(),
                ActiveOrdersValue = activeOrders.Sum(o => o.TotalAmount),
                CompletedOrdersCount = completedOrders.Count(),
                CompletedOrdersValue = completedOrders.Sum(o => o.TotalAmount),
                CancelledOrdersCount = Orders.Count(o => o.Status == "Cancelled"),
                TotalCustomers = Customers.Count,
                CustomersWithOrders = Orders.Select(o => o.CustomerId).Distinct().Count(),
                TotalProductsSold = Orders
                    .Where(o => o.Status != "Cancelled")
                    .SelectMany(o => o.Items)
                    .Sum(i => i.Quantity),
                MostPopularProduct = Orders
                    .Where(o => o.Status != "Cancelled")
                    .SelectMany(o => o.Items)
                    .GroupBy(i => i.ProductName)
                    .OrderByDescending(g => g.Sum(i => i.Quantity))
                    .Select(g => new { ProductName = g.Key, Quantity = g.Sum(i => i.Quantity) })
                    .FirstOrDefault()
            };
            
            return Ok(stats);
        }
    }
}
