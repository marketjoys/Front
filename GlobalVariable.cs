using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;

namespace InfoJoy.WebUI
{
    public static class GlobalVariable
    {
        public static HttpClient webapiclient = new HttpClient();

        static GlobalVariable()
        {
            var BaseUri = ConfigurationManager.AppSettings["ApiBaseAddress"];

            var token = ConfigurationManager.AppSettings["token"];
            webapiclient.BaseAddress = new Uri(BaseUri);
            webapiclient.DefaultRequestHeaders.Clear();
            webapiclient.DefaultRequestHeaders.Authorization
                        = new AuthenticationHeaderValue("authorization-infojoy",token);
            
            webapiclient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

    }
}