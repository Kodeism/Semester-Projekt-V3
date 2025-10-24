using Maleren.Domain.DiscountStrategy;
using Maleren.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MalerenTest.DiscountManagerTest.NonProfit
{
    public class DiscountManagerTests
    {
        DiscountManager _discountManager { get; set; } = null!;
        Customer _testKunde { get; set; } = null!;
        Order _mockOrder { get; set; } = null!;
        decimal Discount;
        public DiscountManagerTests() { }
        [SetUp]
        public void Setup()
        {
            Discount = DiscountSettings.Discounts[CustomerCategory.NonProfit][0];
            _discountManager = new DiscountManager();
            _testKunde = new Customer()
            {
                CustomerCategory = CustomerCategory.NonProfit,
                Name = "TestKunde",
            };
            _mockOrder = new Order() {Customer=_testKunde, Total = 3000 };
        }
        [Test]
        public void GetNonProfitDiscount_Test_Customer_Is_Nonprofit_No_OrderHistory()
        {
            //Arrange
            decimal Forventet = Discount * _mockOrder.Total;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            decimal svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(Forventet));
        }
        [Test]
        public void GetNonProfitDiscount_Test_Customer_Is_Nonprofit_No_With_OrderHistory()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = 2000 });
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = 3000 });
            decimal ForkertForventet = Discount * _mockOrder.Total;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            decimal svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(ForkertForventet));
        }
        [Test]
        public void GetNonProfitDiscount_Test_Customer_Is_B2B()
        {
            //Arrange
            _mockOrder.Customer.CustomerCategory = CustomerCategory.Company;
            double Forventet = 0;
            
            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            decimal svarDiscount = svar.discount;
            
            //Assert
            Assert.That(svarDiscount, Is.EqualTo(Forventet));
        }
        [Test]
        public void GetNonProfitDiscount_Test_Customer_Is_B2C()
        {
            //Arrange
            _mockOrder.Customer.CustomerCategory = CustomerCategory.Private;
            decimal Forventet = 0;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            decimal svarDiscount = svar.discount;
            
            //Assert
            Assert.That(svarDiscount, Is.EqualTo(Forventet));
        }
    }
}
