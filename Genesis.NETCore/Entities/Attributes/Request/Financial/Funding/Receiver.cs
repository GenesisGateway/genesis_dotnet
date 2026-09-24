using Genesis.NetCore.Common;
using Genesis.NetCore.Entities.Enums.Funding;
using System;
using System.Xml.Serialization;

namespace Genesis.NetCore.Entities.Attributes.Request.Financial.Funding
{
    /// <summary>
    /// Funding Transaction Receiver details
    /// </summary>
    [Serializable]
    public class Receiver : IEntity
    {
        /// <summary>
        /// First name of the receiver. For Mastercard with legal receiver type, this field is
        /// used as the organization name.
        /// </summary>
        [XmlElement(ElementName = "first_name")]
        public string FirstName { get; set; }

        /// <summary>
        /// Last name of the receiver. Required for Mastercard natural receivers. For Visa,
        /// always required regardless of receiver type.
        /// </summary>
        [XmlElement(ElementName = "last_name")]
        public string LastName { get; set; }

        /// <summary>
        /// Receiver person type (Mastercard only). Allowed values: natural, legal. If omitted,
        /// natural is used for backward compatibility. Visa ignores this field.
        /// </summary>
        [XmlElement(ElementName = "type")]
        public FundingPartyType? Type { get; set; }

        public bool TypeSpecified
        {
            get
            {
                return this.Type.HasValue;
            }
        }

        /// <summary>
        /// Country code in ISO 3166
        /// </summary>
        [XmlElement(ElementName = "country")]
        public Iso3166CountryCodes? Country { get; set; }

        /// <summary>
        /// Receiver account number. Mandatory for Mastercard. If Sender Reference Number is provided then it becomes optional for VISA.
        /// </summary>
        [XmlElement(ElementName = "account_number")]
        public string AccountNumber { get; set; }

        /// <summary>
        /// Receiver account number type.
        /// </summary>
        [XmlElement(ElementName = "account_number_type")]
        public ReceiverAccountNumberType? AccountNumberType { get; set; }

        public bool AccountNumberTypeSpecified
        {
            get
            {
                return this.AccountNumberType.HasValue;
            }
        }

        /// <summary>
        /// Receiver address. Mandatory for Visa AFTs with cards issued in Canada, Australia,
        /// New Zealand and the South Pacific.
        /// </summary>
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }

        /// <summary>
        /// Receiver address line 2. Only required in case of VISA cards from supported
        /// countries (Ukraine, Canada, Nicaragua, Colombia). Max length 99.
        /// </summary>
        [XmlElement(ElementName = "address2")]
        public string Address2 { get; set; }

        /// <summary>
        /// Receiver street name.
        /// </summary>
        [XmlElement(ElementName = "street_name")]
        public string StreetName { get; set; }

        /// <summary>
        /// Receiver state. Only required in case of VISA and Canadian cards.
        /// </summary>
        [XmlElement(ElementName = "state")]
        public string State { get; set; }

        /// <summary>
        /// Receiver city. Only required in case of VISA and Canadian cards.
        /// </summary>
        [XmlElement(ElementName = "city")]
        public string City { get; set; }

        /// <summary>
        /// Receiver zip code. Only required in case of VISA cards from supported countries
        /// (Ukraine, Canada). Max length 16.
        /// </summary>
        [XmlElement(ElementName = "zip_code")]
        public string ZipCode { get; set; }
    }
}
