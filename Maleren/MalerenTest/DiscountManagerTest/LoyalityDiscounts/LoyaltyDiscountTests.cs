using Maleren.Domain.DiscountStrategy;
using Maleren.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MalerenTest.DiscountManagerTest.LoyalityDiscounts
{
    public abstract class LoyaltyDiscountTests
    {
        //test hvad der sker hvis gyldige ordere lavt inden for den sidste månede er 1 under, 1 over, og lig med
        //test hvad der sker hvis en af ordernes beløb er 1 under eller 1 over.
        //test hvad der sker hvis kunden er B2B
        //test hvad der sker hvis kunden er NonProfit
        //test hvad der sker hvis kunden er B2C
        protected abstract Customer GetCustomer();
        protected abstract decimal GetDiscountAmount();
        protected abstract decimal GetValidOrderTotal();
        protected abstract decimal GetInvalidOrderTotal();
        protected abstract DateTime GetValidOrderDate();
        protected abstract DateTime GetInvalidOrderDate();
        DiscountManager _discountManager { get; set; } = null!;
        Customer _testKunde { get; set; } = null!;
        Order _mockOrder { get; set; } = null!;
        DateTime ValidOrderDate;
        DateTime InvalidOrderDate;
        decimal Discount;
        decimal ValidOrderTotal;
        decimal InvalidOrderTotal;
        public LoyaltyDiscountTests() { }
        [SetUp]
        public void Setup()
        {
            ValidOrderDate = GetValidOrderDate();
            InvalidOrderDate = GetInvalidOrderDate();
            Discount = GetDiscountAmount();
            ValidOrderTotal = GetValidOrderTotal();
            InvalidOrderTotal = GetInvalidOrderTotal();
            _testKunde = GetCustomer();
            _discountManager = new DiscountManager();
            _testKunde.AddOrder(new Order() {Customer=_testKunde, Total = ValidOrderTotal });
            _mockOrder = new Order(){Customer=_testKunde,Total = 3000 };
        }
        [Test]
        public void GetLoyaltyDiscount_Test_Valid_Orders_Ligmed()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = ValidOrderTotal });//+ 1 gyldig order
            var forventet = Discount * _mockOrder.Total;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
        [Test]
        public void GetLoyaltyDiscount_Test_One_ValidOrder_Above()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = ValidOrderTotal + 1 }); //+ 1 gyldig order
            _mockOrder.Customer.AddOrder(new Order() {Customer=_testKunde, Total = ValidOrderTotal }); //+ 1 gyldig order
            var forventet = Discount * _mockOrder.Total;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
        [Test]
        public void GetLoyaltyDiscount_Test_One_OrderTotal_Below()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = InvalidOrderTotal }); //+ 1 ugyldig order
            var forventet = 0;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
        [Test]
        public void GetLoyaltyDiscount_Test_One_OrderDate_Below()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = ValidOrderTotal, Dato=InvalidOrderDate }); //+ 1 ugyldig order
            var forventet = 0;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
        [Test]
        public void GetLoyaltyDiscount_Test_One_OrderDate_And_OrderTotal_Below()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = InvalidOrderTotal }); //+ 1 ugyldig order
            var forventet = 0;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
        [Test]
        public void GetLoyaltyDiscount_Test_Is_Type_B2B()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = ValidOrderTotal }); //+ 1 gyldig order
            _mockOrder.Customer.CustomerCategory = CustomerCategory.Company;
            var forventet = DiscountSettings.Discounts[CustomerCategory.Company][0] * _mockOrder.Total;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
        [Test]
        public void GetLoyaltyDiscount_Test_Is_Type_NonProfit()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = ValidOrderTotal }); //+ 1 gyldig order
            _mockOrder.Customer.CustomerCategory = CustomerCategory.NonProfit;
            var forventet = DiscountSettings.Discounts[CustomerCategory.NonProfit][0] * _mockOrder.Total;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
        [Test]
        public void GetLoyaltyDiscount_Test_Is_Type_Private()
        {
            //Arrange
            _mockOrder.Customer.AddOrder(new Order() { Customer = _testKunde, Total = ValidOrderTotal }); //+ 1 gyldig order
            _mockOrder.Customer.CustomerCategory = CustomerCategory.Private;
            var forventet = DiscountSettings.Discounts[CustomerCategory.Private][0] * _mockOrder.Total;

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
        [Test]
        public void GetLoyaltyDiscount_Test_No_Orders()
        {
            //Arrange
            var forventet = 0;
            _mockOrder.Customer = new Customer() { CustomerCategory = CustomerCategory.Private };

            //Act
            var svar = _discountManager.GetDiscount(_mockOrder);
            var svarDiscount = svar.discount;

            //Assert
            Assert.That(svarDiscount, Is.EqualTo(forventet));
        }
    }
}
