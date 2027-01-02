using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GMM__3.Core
{
    public static class Loc
    {
        public static string Get(string key)
            => Application.Current.TryFindResource(key) as string ?? key;

        public static string Format(string key, params object[] args)
            => string.Format(Get(key), args);
    }
}
