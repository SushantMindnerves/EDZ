using EmployeeDigitalZone.DAL;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;

namespace EmployeeDigitalZone.Infrastructure
{

    public static class NetworkHelper
    {
        public static string GetClientIp(HttpRequestBase request)
        {
            var headerNames = (ConfigurationManager.AppSettings["TrustedProxyHeaders"] ?? "")
                              .Split(',')
                              .Select(h => h.Trim())
                              .Where(h => !string.IsNullOrWhiteSpace(h));

            foreach (var header in headerNames)
            {
                var value = request.Headers[header];
                if (!string.IsNullOrEmpty(value))
                {
                    // X-Forwarded-For can contain a list: client, proxy1, proxy2...
                    var first = value.Split(',')
                                     .Select(x => x.Trim())
                                     .FirstOrDefault();
                    if (IsValidIp(first)) return first;
                }
            }

            var direct = request.UserHostAddress;
            return IsValidIp(direct) ? direct : null;
        }


        public static string GetClientIpAddress()
        {
            var request = System.Web.HttpContext.Current?.Request;
            if (request == null) return null;

            // Check common proxy headers first
            string xForwardedFor = request.Headers["X-Forwarded-For"];
            if (!string.IsNullOrWhiteSpace(xForwardedFor))
            {
                // X-Forwarded-For can be a comma-separated list. Take the first non-empty value.
                string[] ips = xForwardedFor.Split(',')
                                            .Select(s => s.Trim())
                                            .Where(s => !string.IsNullOrWhiteSpace(s))
                                            .ToArray();
                if (ips.Length > 0)
                    return NormalizeIp(ips[0]);
            }

            // Some proxies use X-Real-IP
            string xRealIp = request.Headers["X-Real-IP"];
            if (!string.IsNullOrWhiteSpace(xRealIp))
                return NormalizeIp(xRealIp);

            // ASP.NET/IIS server variables (ARR often sets this too)
            string serverVarForwarded = request.ServerVariables["HTTP_X_FORWARDED_FOR"];
            if (!string.IsNullOrWhiteSpace(serverVarForwarded))
            {
                string[] ips = serverVarForwarded.Split(',')
                                                 .Select(s => s.Trim())
                                                 .Where(s => !string.IsNullOrWhiteSpace(s))
                                                 .ToArray();
                if (ips.Length > 0)
                    return NormalizeIp(ips[0]);
            }

            // Fallback: direct remote address
            string userHostAddress = request.UserHostAddress;
            if (!string.IsNullOrWhiteSpace(userHostAddress))
                return NormalizeIp(userHostAddress);

            // Another fallback: REMOTE_ADDR
            string remoteAddr = request.ServerVariables["REMOTE_ADDR"];
            if (!string.IsNullOrWhiteSpace(remoteAddr))
                return NormalizeIp(remoteAddr);

            return null;
        }


        private static string NormalizeIp(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip)) return null;

            // If there's a port suffix (e.g., "203.0.113.5:12345"), strip it
            int portSep = ip.LastIndexOf(':');
            if (portSep > -1 && ip.IndexOf(':') == portSep) // single ':' typical for IPv4:port
            {
                // Note: IPv6 uses multiple ':' so this simple check avoids breaking IPv6 literals
                ip = ip.Substring(0, portSep);
            }

            // Handle IPv6 loopback forms
            if (ip == "::1") return "127.0.0.1";

            return ip;
        }




        public static string GetIPAddress()
        {
            string IPAddress = string.Empty;
            string hostName = string.Empty;

            hostName = Dns.GetHostName();
            IPAddress[] ipAddresses = Dns.GetHostAddresses(hostName);
            IPAddress = ipAddresses[0].ToString();

            //new
            hostName = Dns.GetHostEntry(IPAddress).HostName;

            // Extract city information from the hostName
            string[] parts = hostName.Split('.');
            if (parts.Length >= 2)
            {
                string city = parts[0].Trim();
                Console.WriteLine($"City: {city}");
            }
            else
            {
                Console.WriteLine($"City not found for IP address: {IPAddress}");
            }
            //end
            return IPAddress;
        }

        public static bool IsRequestFromInternalNetwork(HttpRequestBase request)
        {
            var ipStr = GetClientIp(request);
            var ipS = GetIPAddress();
            if (string.IsNullOrEmpty(ipS)) return false;

            if (!IPAddress.TryParse(ipS, out var ip)) return false;
            string ipRanges = new UserInfoDAL().GetIpRanges();
            //var cidrs = (ConfigurationManager.AppSettings["InternalCidrs"] ?? "")
            //            .Split(',')
            //            .Select(x => x.Trim())
            //            .Where(x => !string.IsNullOrWhiteSpace(x))
            //            .ToList(); 
            var cidrs = (ipRanges)
                        .Split(',')
                        .Select(x => x.Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .ToList();

            foreach (var cidr in cidrs)
            {
                if (IsInCidr(ip, cidr)) {
                    return true;
                 };
            }

            // Also consider RFC1918 private ranges as internal if desired:
            if (IsPrivateIp(ip)) return true;

            return false;
        }

        private static bool IsValidIp(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip)) return false;
            return IPAddress.TryParse(ip, out _);
        }

        public static bool IsPrivateIp(IPAddress ip)
        {
            var bytes = ip.GetAddressBytes();

            // IPv4 only for simplicity; add IPv6 private ranges if needed
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                // 10.0.0.0/8
                if (bytes[0] == 10) return true;
                // 172.16.0.0/12 -> 172.16.0.0 to 172.31.255.255
                if (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) return true;
                // 192.168.0.0/16
                if (bytes[0] == 192 && bytes[1] == 168) return true;
                // Loopback 127.0.0.0/8
                if (bytes[0] == 127) return true;
                // Link-local 169.254.0.0/16
                if (bytes[0] == 169 && bytes[1] == 254) return true;
            }

            // Basic IPv6 private equivalents (unique local addresses fc00::/7)
            //if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
            //{
            //    var b0 = bytes[0];
            //    // fc00::/7 means 0b11111100 (0xFC) or 0xFD
            //    if (b0 == 0xFC || b0 == 0xFD) return true;
            //    // Loopback ::1
            //    if (IPAddress.IsLoopback(ip)) return true;
            //    // Link-local fe80::/10
            //    if (b0 == 0xFE && (bytes[1] & 0xC0) == 0x80) return true;
            //}

            return false;
        }

        /// <summary>
        /// CIDR check for IPv4 and IPv6 (supports "x.x.x.x/n" or "xxxx:.../n")
        /// </summary>
        public static bool IsInCidr(IPAddress ip, string cidr)
        {
            var parts = cidr.Split('/');
            if (parts.Length != 2) return false;

            if (!IPAddress.TryParse(parts[0], out var network)) return false;
            if (!int.TryParse(parts[1], out var prefixLen)) return false;

            var ipBytes = ip.GetAddressBytes();
            var netBytes = network.GetAddressBytes();

            // Normalize family
            if (ip.AddressFamily != network.AddressFamily) return false;

            var byteCount = ipBytes.Length;
            var fullBytes = prefixLen / 8;
            var remainingBits = prefixLen % 8;

            for (int i = 0; i < fullBytes; i++)
            {
                if (ipBytes[i] != netBytes[i]) return false;
            }

            if (remainingBits > 0)
            {
                int mask = 0xFF << (8 - remainingBits) & 0xFF;
                if ((ipBytes[fullBytes] & mask) != (netBytes[fullBytes] & mask))
                    return false;
            }

            return true;
        }
    }

}