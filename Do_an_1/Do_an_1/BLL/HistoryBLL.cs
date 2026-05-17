using Do_an_1.DAL;
using System.Data;

namespace Do_an_1.BLL
{
    internal class HistoryBLL
    {
        HistoryDAL historyDAL = new HistoryDAL();

        public DataTable GetHistory()
        {
            return historyDAL.GetPredictionHistory();
        }
    }
}
