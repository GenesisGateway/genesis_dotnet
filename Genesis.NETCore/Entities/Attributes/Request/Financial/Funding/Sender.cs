using Genesis.NetCore.Entities.Enums.Funding;
using System;
using System.Xml.Serialization;

namespace Genesis.NetCore.Entities.Attributes.Request.Financial.Funding
{
    /// <summary>
    /// Funding Transaction Sender details. Required for Visa transactions.
    /// </summary>
    [Serializable]
    public class Sender : IEntity
    {
        /// <summary>
        /// Sender name. Required for Visa regardless of sender type (Visa ignores type). For
        /// Mastercard, required only when sender type is legal (used as the organization name).
        /// </summary>
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

        /// <summary>
        /// Sender person type (Mastercard only). Allowed values: natural, legal. If omitted,
        /// the sender is treated as natural. Visa ignores this field.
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
        /// Sender Reference Number. Mandatory for Visa; limited to 16 chars, normalized to
        /// latin letters, numbers and spaces.
        /// </summary>
        [XmlElement(ElementName = "reference_number")]
        public string ReferenceNumber { get; set; }

        /// <summary>
        /// Sender country. Only required in case of VISA. If not provided billing address is
        /// used. Free-form string per the gateway API (no ISO 3166 / length constraint).
        /// </summary>
        [XmlElement(ElementName = "country")]
        public string Country { get; set; }

        /// <summary>
        /// Sender address
        /// </summary>
        [XmlElement(ElementName = "address")]
        public string Address { get; set; }

        /// <summary>
        /// Sender state
        /// </summary>
        [XmlElement(ElementName = "state")]
        public string State { get; set; }

        /// <summary>
        /// Sender city
        /// </summary>
        [XmlElement(ElementName = "city")]
        public string City { get; set; }
    }
}
