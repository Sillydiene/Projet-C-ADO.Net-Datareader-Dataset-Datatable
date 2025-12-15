using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjetRemaxPartie2_Silly
{
    public static class clsGlobal
    {
        public static DataSet setRemax;
        public static SqlDataAdapter adpadmin, adpagent, adpclient, adpmaison;
    }
}
