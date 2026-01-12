using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GrupoFormula.Testigos.Areas.Testigos.Models
{
    public class PermissionUIModel
    {
        public Int16 PermissionId { get; set; }
        public Int16 ModuleId { get; set; }
        public string Description { get; set; }
        public string DescriptionModulo { get; set; }
        public string LongDescription { get; set; }
        public string PermissionKey { get; set; }
    }
}