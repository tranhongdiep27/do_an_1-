using Do_an_1.DAL;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Do_an_1.BLL
{
    internal class PredictionBLL
    {
        PredictionDAL predictionDAL = new PredictionDAL();
        public DataTable GetCustomers()
        {
            return predictionDAL.GetCustomers();
        }

        public DataTable GetCustomerInfo(int id)
        {
            return predictionDAL.GetCustomerInfo(id);
        }
        public async Task<float> PredictAmount(
            int customerId
        )
        {
            DataTable dt = predictionDAL.GetCustomerPredictionData( customerId);

            if (dt.Rows.Count == 0)
                return 0;

            float age =
                float.Parse(
                    dt.Rows[0]["Age"].ToString()
                );
            float salary =
                float.Parse(
                    dt.Rows[0]["Salary"].ToString()
                );

            float netWorth =
                float.Parse(
                    dt.Rows[0]["NetWorth"].ToString()
                );

            var requestData = new
            {
                age = age,
                salary = salary,
                net_worth = netWorth
            };
            string json =
                JsonConvert.SerializeObject(
                    requestData
                );

            HttpClient client = new HttpClient();

            StringContent content =
                new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"
                );
            HttpResponseMessage response =
                await client.PostAsync(
                    "http://127.0.0.1:8000/predict",
                    content
                );

            string responseString =
                await response.Content
                    .ReadAsStringAsync();

            JObject result = JObject.Parse(responseString);

            float prediction =
                float.Parse(
                    result["prediction"].ToString()
                );
            predictionDAL.SavePredictionHistory(
               customerId,
               prediction
           );

            return prediction;
        }
    }
}
