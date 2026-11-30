using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.NumberBaseConverter
{
    /// <summary>
    /// Query options for the Number Base Converter API
    /// </summary>
    public class NumberBaseConverterQueryOptions
    {
        /// <summary>
        /// The number to convert. Prefixes matching the base (0x or # for hex, 0b for binary, 0o for octal) and space or underscore digit grouping are accepted
        /// </summary>
        [JsonProperty("value")]
        public string Value { get; set; }

        /// <summary>
        /// Source base (default: 10, or the base a 0x, #, 0b or 0o prefix names)
        /// </summary>
        [JsonProperty("from")]
        public int? From { get; set; }

        /// <summary>
        /// Target base (returns all common bases if not specified)
        /// </summary>
        [JsonProperty("to")]
        public int? To { get; set; }
    }
}
