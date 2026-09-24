using System;
using System.Xml.Serialization;

namespace Genesis.NetCore.Entities.Enums.Funding
{
    /// <summary>
    /// Funding Transaction party (receiver / sender) person type.
    /// Mastercard only; Visa ignores this field.
    /// </summary>
    [Serializable]
    public enum FundingPartyType
    {
        /// <summary>
        /// Natural person. Default when the type is omitted.
        /// </summary>
        [XmlEnum("natural")]
        Natural,

        /// <summary>
        /// Legal entity. The name/first_name is used as the organization name.
        /// </summary>
        [XmlEnum("legal")]
        Legal
    }
}
