using System.Text;
using Genesis.NetCore.Common;
using Genesis.NetCore.Entities.Attributes.Request.Financial.Funding;
using Genesis.NetCore.Entities.Enums.Funding;
using Genesis.NetCore.Entities.Requests.Initial;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Genesis.NetCore.Specs.Entities.Attributes.Request.Financial
{
    [TestClass]
    public class describe_funding_attributes
    {
        private static FundingAttributes CreateFullFunding()
        {
            return new FundingAttributes
            {
                IdentifierType = IdentifierType.BusinessDisbursement,
                BusinessApplicationIdentifier = BusinessApplicationIdentifier.FundsDisbursement,
                Receiver = new Receiver
                {
                    FirstName = "John",
                    LastName = "Doe",
                    Type = FundingPartyType.Natural,
                    Country = Iso3166CountryCodes.US,
                    AccountNumber = "john.doe@example.com",
                    AccountNumberType = ReceiverAccountNumberType.Email,
                    Address = "1 Example Street",
                    Address2 = "Suite 100",
                    StreetName = "Example Boulevard",
                    State = "CA",
                    City = "Springfield",
                    ZipCode = "12345"
                },
                Sender = new Sender
                {
                    Name = "Jane Roe",
                    Type = FundingPartyType.Legal,
                    ReferenceNumber = "1234567890",
                    Country = "US",
                    Address = "2 Sample Avenue",
                    State = "NY",
                    City = "Metropolis"
                }
            };
        }

        private static string SerializeToString(Genesis.NetCore.Entities.IEntity entity)
        {
            return Encoding.UTF8.GetString(XmlSerializationHelpers.Serialize(entity));
        }

        [TestMethod]
        public void it_should_serialize_and_deserialize_correctly()
        {
            CreateFullFunding().should_serialize_and_deserialize();
        }

        [TestMethod]
        public void it_should_serialize_all_new_receiver_fields()
        {
            var xml = SerializeToString(CreateFullFunding());

            StringAssert.Contains(xml, "<type>natural</type>");
            StringAssert.Contains(xml, "<address2>Suite 100</address2>");
            StringAssert.Contains(xml, "<street_name>Example Boulevard</street_name>");
            StringAssert.Contains(xml, "<zip_code>12345</zip_code>");
            StringAssert.Contains(xml, "<account_number_type>email</account_number_type>");
        }

        [TestMethod]
        public void it_should_serialize_the_sender_type()
        {
            var xml = SerializeToString(CreateFullFunding());

            StringAssert.Contains(xml, "<type>legal</type>");
        }

        [TestMethod]
        public void it_should_serialize_other_account_number_type_as_other()
        {
            var funding = CreateFullFunding();
            funding.Receiver.AccountNumberType = ReceiverAccountNumberType.Other;

            var xml = SerializeToString(funding);

            StringAssert.Contains(xml, "<account_number_type>other</account_number_type>");
        }

        [TestMethod]
        public void it_should_omit_type_when_not_set()
        {
            var funding = CreateFullFunding();
            funding.Receiver.Type = null;
            funding.Sender.Type = null;

            var xml = SerializeToString(funding);

            Assert.IsFalse(xml.Contains("<type>"));
        }
    }

    [TestClass]
    public class describe_funding_on_requests
    {
        private static FundingAttributes SimpleFunding()
        {
            return new FundingAttributes
            {
                BusinessApplicationIdentifier = BusinessApplicationIdentifier.FundsDisbursement,
                Receiver = new Receiver
                {
                    FirstName = "Doko",
                    LastName = "Doe",
                    Country = Iso3166CountryCodes.US,
                    AccountNumber = "john.doe@example.com"
                }
            };
        }

        private static string SerializeToString(Genesis.NetCore.Entities.IEntity entity)
        {
            return Encoding.UTF8.GetString(XmlSerializationHelpers.Serialize(entity));
        }

        [TestMethod]
        public void it_should_serialize_funding_on_sale()
        {
            var sale = new Sale
            {
                Id = "id",
                Amount = 1,
                Currency = Iso4217CurrencyCodes.USD,
                Funding = SimpleFunding()
            };

            StringAssert.Contains(SerializeToString(sale), "<funding>");
        }

        [TestMethod]
        public void it_should_serialize_funding_on_apple_pay()
        {
            var applePay = new ApplePay
            {
                PaymentToken = "token",
                Funding = SimpleFunding()
            };

            StringAssert.Contains(SerializeToString(applePay), "<funding>");
        }

        [TestMethod]
        public void it_should_serialize_funding_on_google_pay()
        {
            var googlePay = new GooglePay
            {
                PaymentToken = "token",
                Funding = SimpleFunding()
            };

            StringAssert.Contains(SerializeToString(googlePay), "<funding>");
        }

        [TestMethod]
        public void it_should_omit_funding_on_apple_pay_when_not_set()
        {
            var applePay = new ApplePay
            {
                PaymentToken = "token"
            };

            Assert.IsFalse(SerializeToString(applePay).Contains("<funding>"));
        }

        [TestMethod]
        public void it_should_omit_funding_on_google_pay_when_not_set()
        {
            var googlePay = new GooglePay
            {
                PaymentToken = "token"
            };

            Assert.IsFalse(SerializeToString(googlePay).Contains("<funding>"));
        }
    }
}
