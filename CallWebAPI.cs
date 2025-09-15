using RestSharp;
using RestSharp.Serialization.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Helpers;

namespace InfoJoy.WebUI
{
    
        public class RestAPICall
        {
            private static string baseURL = ConfigurationManager.AppSettings["ApiBaseAddress"];
        public static IRestResponse RestCall<T>(T param, string action)
            {
                var client = new RestClient(baseURL + "/" + action);
                IRestRequest request = new RestRequest();
                request.Method = Method.POST;
                request.RequestFormat = DataFormat.Json;
                request.AddBody(param);
                var response = client.Execute(request);
                return response;
            }

        public static IRestResponse RestGetCall<T>(T param, string action)
        {
            var client = new RestClient(baseURL + action);
            IRestRequest request = new RestRequest();
            request.Method = Method.GET;
            request.RequestFormat = DataFormat.Json;
            request.AddBody(param);
            var response = client.Execute(request);
            return response;
        }
    }
    public class RestGetAPICall
    {
        private static string baseURL = ConfigurationManager.AppSettings["ApiBaseAddress"];
        public static IRestResponse RestGetCall<T>(T param, string action)
        {
            var client = new RestClient(baseURL + "/" + action);
            IRestRequest request = new RestRequest();
            request.Method = Method.GET;
            request.RequestFormat = DataFormat.Json;
            //request.AddBody(param);
            request.AddParameter("UserId", param);
            var response = client.Execute(request);
            return response;
        }

        public static IRestResponse Call<T>(T param, bool p ,string action)
        {
            var client = new RestClient(baseURL +  action);
            IRestRequest request = new RestRequest();
            request.Method = Method.GET;
            request.RequestFormat = DataFormat.Json;
            request.AddParameter("ListId", param);
            request.AddParameter("IsEmail", p);
            var response = client.Execute(request);
            return response;
        }
    }
}
