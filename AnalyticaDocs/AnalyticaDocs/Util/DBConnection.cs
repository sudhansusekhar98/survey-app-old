
using Azure;
using Microsoft.Identity.Client;

namespace AnalyticaDocs.Util
{
    public abstract class DBConnection
    {
        // 🔐 Hardcoded string — suitable for isolated environments
        private static readonly string cs = "Server=(Local);Database=VLAccess;Integrated Security=True;Connect Timeout=360000;TrustServerCertificate=True";
        public static string ConnectionString => cs;        
    }
}
