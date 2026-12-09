/* PaPouch "TME" ethernet thermometer communication library (TCP)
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
using System.Text.RegularExpressions;

namespace EthernetSensor {

    /// <summary>
    /// This class represents the "TME" ethernet thermometer from PaPouch Electronic, connected using TCP/IP.
    /// </summary>
    class PapouchSensorTmeTcp {
        private const string TcpDataFormat = @"^\*B1E1[\+\-]\d{3}\.\d{1}$"; // Expected reply format for TCP sensor
        private string _host;                                                        // Host name or IP address
        private int _port;                                                           // TCP port to connect (default 10001)

        /// <summary>
        /// Gets or sets read timeout in miliseconds. Default is 15000.
        /// </summary>
        public int ReadTimeout { get; set; } = 15000;

        /// <summary>
        /// Gets or sets TCP port number. Default is 10001.
        /// </summary>
        public int Port {
            get => _port;
            set {
                if (value < 1 || value > 65535) throw new ArgumentOutOfRangeException("value", value, "Port must be between 1 and 65535.");
                _port = value;
            }
        }

        /// <summary>
        /// Gets or sets TME host name or IP address.
        /// </summary>
        public string Host {
            get => _host;
            set {
                if (value == null) throw new ArgumentNullException();
                if (value == "") throw new ArgumentException("Host cannot be empty.");
                _host = value;
            }
        }

        /// <summary>
        /// Initializes instance of this class using default port.
        /// </summary>
        /// <param name="host">TME host name or IP address.</param>
        public PapouchSensorTmeTcp(string host) {
            this.Host = host;
            this.Port = 10001;
        }

        /// <summary>
        /// Initializes instance of this class.
        /// </summary>
        /// <param name="host">TME host name or IP address.</param>
        /// <param name="port">TCP port number.</param>
        public PapouchSensorTmeTcp(string host, int port) {
            this.Host = host;
            this.Port = port;
        }
        
        /// <summary>
        /// Reads current temperature
        /// </summary>
        /// <returns>Current temperature in degrees of Celsius.</returns>
        public float ReadSample() {
            // Get raw data
            string td;
            System.Net.Sockets.TcpClient c = new System.Net.Sockets.TcpClient();
            try {
                c.ReceiveTimeout = this.ReadTimeout;
                c.Connect(this.Host, this.Port);
                td = new System.IO.StreamReader(c.GetStream()).ReadLine();
            }
            finally {
                c.Close();
            }

            if (td == null) {
                return 0;
            }

            // Parse the temperature data from the response string
            if (!Regex.IsMatch(td, TcpDataFormat)) {
                throw new FormatException($"Sensor returned data in unexpected format: '{td}'.");
            }
            return float.Parse(
                td.Substring(5),
                System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture);
        }
    }

}
