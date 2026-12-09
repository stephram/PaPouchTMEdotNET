/* PaPouch "TME" ethernet thermometer communication library (HTTP)
 * 
 * Copyright (c) Michal Altair Valasek - Altairis, 2006 | www.altairis.cz
 * 
 * This program is free software licensed under terms of the BSD license:
 * 
 * Redistribution and use in source and binary forms, with or without
 * modification, are permitted provided that the following conditions are met:
 * - Redistributions of source code must retain the above copyright notice,
 *   this list of conditions and the following disclaimer.
 * - Redistributions in binary form must reproduce the above copyright notice,
 *   this list of conditions and the following disclaimer in the documentation
 *   and/or other materials provided with the distribution.
 * - Neither the name of Michal Altair Valasek, Altairis nor the names of its
 *   contributors may be used to endorse or promote products derived from this
 *   software without specific prior written permission.
 * 
 * THIS SOFTWARE IS PROVIDED BY THE COPYRIGHT HOLDERS AND CONTRIBUTORS "AS IS"
 * AND ANY EXPRESS OR IMPLIED WARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE
 * IMPLIED WARRANTIES OF MERCHANTABILITY AND FITNESS FOR A PARTICULAR PURPOSE
 * ARE DISCLAIMED. IN NO EVENT SHALL THE COPYRIGHT OWNER OR CONTRIBUTORS BE
 * LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR
 * CONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF
 * SUBSTITUTE GOODS OR SERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS
 * INTERRUPTION) HOWEVER CAUSED AND ON ANY THEORY OF LIABILITY, WHETHER IN
 * CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING NEGLIGENCE OR OTHERWISE)
 * ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF ADVISED OF THE
 * POSSIBILITY OF SUCH DAMAGE.
 */

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace EthernetSensor {

    /// <summary>
    /// This class represents the "TME" ethernet thermometer from PaPouch Electronic, connected using HTTP.
    /// </summary>
    class PapouchSensorTmeHttp {
        private string url;

        /// <summary>
        /// Gets or sets URL of thermometer's XML file, ie. 'http://thermometer/tme.xml'.
        /// </summary>
        public string Url {
            get { return url; }
            set {
                if (value == null) throw new ArgumentNullException();
                if (!Uri.IsWellFormedUriString(value, UriKind.Absolute)) throw new ArgumentException("URL is not well formed.");
                url = value;
            }
        }

        /// <summary>
        /// Initializes instance of this class.
        /// </summary>
        /// <param name="url">URL of thermometer's XML file, ie. 'http://thermometer/tme.xml'.</param>
        public PapouchSensorTmeHttp(string url) {
            this.Url = url;
        }

        /// <summary>
        /// Reads current temperature
        /// </summary>
        /// <returns>Current temperature in degrees of Celsius.</returns>
        public float ReadSample() { 
            // Download XML document from TME
            XmlDocument doc = new XmlDocument();
            doc.Load(url);

            // Get temperature
            XmlNode valueNode = doc.SelectSingleNode("/thermometer/temperature");
            return float.Parse(valueNode.InnerText) / 10;
        }
    }

}
