using MembershipLibrary;
namespace FitnessClub.Tests
{
    [TestFixture]
    public class TestsCreateVipUser
    {
        [SetUp]
        public void Setup()
        {
            Console.WriteLine("Start test");
        }

        [TearDown]
        public void Teardown()
        {
            Console.WriteLine("Teardown test");
        }

        [TestCase("Murlackovich Murlack mmm")]
        [TestCase("1234")]
        [TestCase("Murl")]
        public void TestCreateVIP_name_default(string name)
        {
            //Arrange
            VipMembership vipMembership = new VipMembership(
                ClientName: name
                );
            Console.WriteLine($"vipMembership.ClientName: {vipMembership.ClientName}");
            //Assert
            Assert.That(vipMembership.ClientName, Is.EqualTo(name));
        }

        [Test]
        public void TestCreateVIP_yearmonthday_today()
        {
            //Arrange
            DateTime dateTime = DateTime.Today;

            VipMembership vipMembership = new VipMembership(
                StartDate: dateTime
                );
            Console.WriteLine($"vipMembership.StartDate: {vipMembership.StartDate}");
            //Assert
            Assert.That(vipMembership.StartDate, Is.EqualTo(dateTime));
        }

        [TestCase(100)]
        public void TestCreateVIP_price_100(decimal price)
        {
            //Arrange
            VipMembership vipMembership = new VipMembership(
                BasePrice: price);
            Console.WriteLine($"vipMembership.BasePrice: {vipMembership.BasePrice}");
            //Assert
            Assert.That(vipMembership.BasePrice, Is.EqualTo(price));
        }

        [TestCase(true)]
        public void TestCreateVIP_hasPersonalTrainer_true(bool hasPersonalTrainer)
        {
            //Arrange
            VipMembership vipMembership = new VipMembership(
                hasPersonalTrainer: hasPersonalTrainer);
            Console.WriteLine($"vipMembership.HasPersonalTrainer: {vipMembership.HasPersonalTrainer}");
            //Assert
            Assert.That(vipMembership.HasPersonalTrainer, Is.True);
        }

        [TestCase(true)]
        public void TestCreateVIP_UserVip_true(bool userVip)
        {
            //Arrange
            VipMembership vipMembership = new VipMembership(
                UserVip: userVip);
            Console.WriteLine($"vipMembership.Vip: {vipMembership.Vip}");
            //Assert
            Assert.That(vipMembership.Vip, Is.True);
        }

        [Test]
        public void TestCreateVIP_FinalPrice_()
        {
            VipMembership vipMembership = new VipMembership(
                StartDate: DateTime.Today,
                BasePrice: 10,
                hasPersonalTrainer: true,
                UserVip: true
                );

            decimal result = vipMembership.CalculateFinalPrice();
            const int number = 500;

            decimal finalPrice = (vipMembership.BasePrice * (vipMembership.EndDate - vipMembership.StartDate).Days) + number;
            finalPrice += (vipMembership.HasPersonalTrainer) ? 3000 : 0;
            finalPrice = (finalPrice < 1) ? 0 : finalPrice;

            Assert.That(result, Is.EqualTo(finalPrice));
        }
    }
}
