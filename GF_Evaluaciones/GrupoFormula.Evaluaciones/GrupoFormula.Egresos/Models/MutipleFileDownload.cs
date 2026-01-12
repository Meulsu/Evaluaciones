using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Runtime.InteropServices;
using System.Net;

namespace GrupoFormula.Testigos.Areas.Compras.Models
{


    public class NetworkConnection : IDisposable
    {
        string _networkName;

        public NetworkConnection(string networkName,
            NetworkCredential credentials)
        {
            _networkName = networkName;

            var netResource = new NetResource()
            {
                Scope = ResourceScope.GlobalNetwork,
                ResourceType = ResourceType.Disk,
                DisplayType = ResourceDisplaytype.Share,
                RemoteName = networkName
            };

            var userName = string.IsNullOrEmpty(credentials.Domain)
                ? credentials.UserName
                : string.Format(@"{0}\{1}", credentials.Domain, credentials.UserName);

            var result = WNetAddConnection2(
                netResource,
                credentials.Password,
                userName,
                0);

            if (result != 0)
            {
                throw new System.ComponentModel.Win32Exception(result, "Error connecting to remote share" + credentials.Password.ToString() + "--" + credentials.Domain + credentials.UserName);
            }
        }

        ~NetworkConnection()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            WNetCancelConnection2(_networkName, 0, true);
        }

        [DllImport("mpr.dll")]
        private static extern int WNetAddConnection2(NetResource netResource,
            string password, string username, int flags);

        [DllImport("mpr.dll")]
        private static extern int WNetCancelConnection2(string name, int flags,
            bool force);
    }

    [StructLayout(LayoutKind.Sequential)]
    public class NetResource
    {
        public ResourceScope Scope;
        public ResourceType ResourceType;
        public ResourceDisplaytype DisplayType;
        public int Usage;
        public string LocalName;
        public string RemoteName;
        public string Comment;
        public string Provider;
    }

    public enum ResourceScope : int
    {
        Connected = 1,
        GlobalNetwork,
        Remembered,
        Recent,
        Context
    };

    public enum ResourceType : int
    {
        Any = 0,
        Disk = 1,
        Print = 2,
        Reserved = 8,
    }

    public enum ResourceDisplaytype : int
    {
        Generic = 0x0,
        Domain = 0x01,
        Server = 0x02,
        Share = 0x03,
        File = 0x04,
        Group = 0x05,
        Network = 0x06,
        Root = 0x07,
        Shareadmin = 0x08,
        Directory = 0x09,
        Tree = 0x0a,
        Ndscontainer = 0x0b
    }

    public class MutipleFileDownload
    {

        public class FileInfo2
        {
          public  int FileId { get; set; }
            public string FileName { get; set; }
            public string FilePath { get; set; }
        }

            public List<FileInfo2> GetFile()
        {

            List<FileInfo2> listFiles = new List<FileInfo2>();
         

            NetworkCredential NCredentials = new NetworkCredential("pac", "xzLC3@my", "172.16.0.16");
            //userName   --> Serevr User Name  
            //passWord   --> Server Password  
            //DomainName --> Yourdomain Name  

            // If server your server not in domain user below line  
            //NetworkCredential NCredentials = new NetworkCredential("userNmae","passWord");  

            //Path For download From Network Path.  

            using (new NetworkConnection(@"\\172.16.0.16\doc_pac", NCredentials))
            {

                string fileSavePath = @"\\172.16.0.16\doc_pac";
                DirectoryInfo dirInfo = new DirectoryInfo(fileSavePath);

                int i = 0;
                foreach (var item in dirInfo.GetFiles())
                {
                    listFiles.Add(new FileInfo2()
                    { 

                        FileId = i + 1,
                        FileName = item.Name,
                        FilePath = dirInfo.FullName + @"\" + item.Name

                    });
                    i = i + 1;
                }
            }
            return listFiles;

        }


        public byte[] GetFilename(string name)
        {

            List<FileInfo2> listFiles = new List<FileInfo2>();


            NetworkCredential NCredentials = new NetworkCredential("pac", "xzLC3@my", "172.16.0.16");
            //userName   --> Serevr User Name  
            //passWord   --> Server Password  
            //DomainName --> Yourdomain Name  

            // If server your server not in domain user below line  
            //NetworkCredential NCredentials = new NetworkCredential("userNmae","passWord");  

            //Path For download From Network Path.  
            byte[] fileBytes;
            using (new NetworkConnection(@"\\172.16.0.16\doc_pac", NCredentials))
            {

                string fileSavePath = name;
               

                fileBytes = System.IO.File.ReadAllBytes(fileSavePath);

            }
            return fileBytes;

        }



        public string SaveFilename(HttpPostedFileBase file, string name)
        {

            List<FileInfo2> listFiles = new List<FileInfo2>();


            NetworkCredential NCredentials = new NetworkCredential("pac", "xzLC3@my", "172.16.0.63");
            //userName   --> Serevr User Name  
            //passWord   --> Server Password  
            //DomainName --> Yourdomain Name  

            // If server your server not in domain user below line  
            //NetworkCredential NCredentials = new NetworkCredential("userNmae","passWord");  

            //Path For download From Network Path.  
            byte[] fileBytes;
            using (new NetworkConnection(@"\\172.16.0.16\doc_pac", NCredentials))
            {

                string fileSavePath = name;

                file.SaveAs(fileSavePath);

            }
            return "";

        }
    }
}