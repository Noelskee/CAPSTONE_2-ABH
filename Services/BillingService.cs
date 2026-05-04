using HotelEase.Models;

namespace HotelEase.Services
{
    public class BillingService
    {
        private const decimal SeniorPwdDiscountRate = 0.20m; // 20% per PH law RA 9994 / RA 10754

        public (decimal total, decimal discount, decimal amountDue) ComputeBilling(
            decimal ratePerNight, int nights, bool isSenior, bool isPwd)
        {
            decimal total = ratePerNight * nights;
            decimal discount = (isSenior || isPwd) ? total * SeniorPwdDiscountRate : 0;
            decimal amountDue = total - discount;
            return (total, discount, amountDue);
        }

        public string GenerateReferenceNumber()
        {
            var now = DateTime.Now;
            return $"HE-{now:yyyyMMdd}-{new Random().Next(1000, 9999)}";
        }
    }
}
