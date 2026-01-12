using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.DirectoryServices.AccountManagement;
using System.Linq;
using System.Text;
using System.Web;

namespace GrupoFormula.Evaluaciones.Services
{
    public class ToolsEva
    {

        private String _path;
        private String _filterAttribute;
        private List<adProp> usrProps = new List<adProp>();

        public ToolsEva(String path)
        {
            _path = path;
        }

        public bool IsAuthenticated(String domain, String username, String pwd, out List<adProp> props)
        {
            String domainAndUsername = domain + @"\" + username;
            DirectoryEntry entry = new DirectoryEntry(_path, domainAndUsername, pwd);
            //OtherWay(username);
            try
            {//Bind to the native AdsObject to force authentication.
                Object obj = entry.NativeObject;
                DirectorySearcher search = new DirectorySearcher(entry);
                search.Filter = "(SAMAccountName=" + username + ")";
                //search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();
                if (null == result)
                {
                    props = usrProps;
                    return false;
                }
                usrProps = new List<adProp>();
                ResultPropertyCollection myResultPropColl = result.Properties;
                string sProps = string.Empty;
                foreach (string myKey in myResultPropColl.PropertyNames)
                {
                    foreach (Object myCollection in myResultPropColl[myKey])
                    {
                        adProp cProp = new adProp();
                        cProp.pName = myKey;
                        cProp.pValue = myCollection.ToString();
                        usrProps.Add(cProp);
                        //sProps += myKey + "|" + myCollection.ToString();
                    }
                }
                props = usrProps;
                //Update the new path to the user in the directory.
                _path = result.Path;
                _filterAttribute = (String)result.Properties["cn"][0];
            }
            catch (Exception ex)
            {
                throw new Exception("Error authenticating user. " + ex.Message);
            }
            return true;
        }


        private void OtherWay(String username)
        {
            PrincipalContext ctx = new PrincipalContext(
                ContextType.Domain,
                "grupoformula.com.mx");

            UserPrincipal up = UserPrincipal.FindByIdentity(
                ctx, IdentityType.Sid,
                username);

            /*
             * 
             */
            DirectoryEntry entry = up.GetUnderlyingObject() as DirectoryEntry;
            PropertyCollection props = entry.Properties;

            /*
             * 
             */
            List<adProp> usrPropsNW = new List<adProp>();
            foreach (string propName in props.PropertyNames)
            {
                adProp cProp = new adProp();
                cProp.pName = propName;
                if (entry.Properties[propName].Value != null)
                {
                    cProp.pValue = entry.Properties[propName].Value.ToString();
                }
                else
                {
                    cProp.pValue = "NULL";
                }
                usrPropsNW.Add(cProp);
            }
        }
        public struct adProp
        {
            public string pName { get; set; }
            public string pValue { get; set; }
        }
        public String GetGroups()
        {
            DirectorySearcher search = new DirectorySearcher(_path);
            search.Filter = "(cn=" + _filterAttribute + ")";
            search.PropertiesToLoad.Add("memberOf");
            StringBuilder groupNames = new StringBuilder();

            try
            {
                SearchResult result = search.FindOne();

                int propertyCount = result.Properties["memberOf"].Count;

                String dn;
                int equalsIndex, commaIndex;

                for (int propertyCounter = 0; propertyCounter < propertyCount; propertyCounter++)
                {
                    dn = (String)result.Properties["memberOf"][propertyCounter];

                    equalsIndex = dn.IndexOf("=", 1);
                    commaIndex = dn.IndexOf(",", 1);
                    if (-1 == equalsIndex)
                    {
                        return null;
                    }

                    groupNames.Append(dn.Substring((equalsIndex + 1), (commaIndex - equalsIndex) - 1));
                    groupNames.Append("|");

                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error obtaining group names. " + ex.Message);
            }
            return groupNames.ToString();
        }
        public List<string> ADUsers()
        {
            List<string> lstResult = new List<string>();
            using (var context = new PrincipalContext(ContextType.Domain, "grupoformula.com.mx"))
            {
                using (var searcher = new PrincipalSearcher(new UserPrincipal(context)))
                {
                    foreach (var result in searcher.FindAll())
                    {
                        DirectoryEntry de = result.GetUnderlyingObject() as DirectoryEntry;
                        lstResult.Add(de.Properties["samaccountname"].Value + "|" + de.Properties["displayname"].Value);
                    }
                }
            }
            return lstResult;
        }

    }
}