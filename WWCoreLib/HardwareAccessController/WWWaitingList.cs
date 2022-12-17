using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace WWCoreLib.HardwareAccessController
{
    public class WWWaitingList
    {
        private Dictionary<List<WWPurpose>, List<WWConnection>> wl = null;

        public WWWaitingList()
        {
            wl = new Dictionary<List<WWPurpose>, List<WWConnection>>();
        }

        public void Add(WWConnection waitingCon, params WWPurpose[] types)
        {
            if (waitingCon == null || types == null) return;
            bool found = false;
            foreach (List<WWPurpose> tl in wl.Keys)
                if (FitsCase(tl, types))
                {
                    found = true;
                    if (!wl[tl].Contains(waitingCon)) wl[tl].Add(waitingCon);
                    break;
                }
            if (!found)
                wl.Add(new List<WWPurpose>(types), new List<WWConnection>(new WWConnection[] { waitingCon }));
        }
        public void Remove(params WWPurpose[] types)
        {
            if (types == null) return;
            List<List<WWPurpose>> toDelete = new List<List<WWPurpose>>();
            foreach (List<WWPurpose> tl in wl.Keys)
                if (FitsCase(tl, types))
                    toDelete.Add(tl);
            while(toDelete.Count > 0)
            {
                wl.Remove(toDelete[0]);
                toDelete.RemoveAt(0);
            }
        }
        public WWConnection[] Get(params WWPurpose[] types)
        {
            if (types == null) return null;
            List<WWConnection> cons = new List<WWConnection>();
            foreach (List<WWPurpose> tl in wl.Keys)
                if (FitsCase(tl, types))
                    foreach (WWConnection con in wl[tl])
                        if (!cons.Contains(con)) cons.Add(con);
            if (cons.Count > 0)
                return cons.ToArray();
            return null;
        }
        private bool FitsCase(List<WWPurpose> tl, params WWPurpose[] types)
        {
            if (types.Length > tl.Count) return false;
            foreach (WWPurpose t in types)
                if (!tl.Contains(t))
                    return false;
            return true;
        }
    }
}
