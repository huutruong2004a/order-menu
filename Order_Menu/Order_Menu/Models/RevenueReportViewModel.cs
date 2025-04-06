namespace Order_Menu.Models
{
    public class RevenueReportViewModel
    {
        public string FilterType { get; set; } = "DateRange"; // Kiểu lọc: DateRange, Day, Month, Year, Quarter
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }
        public int? Quarter { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<OrderHistory> OrderHistories { get; set; } = new List<OrderHistory>();
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}