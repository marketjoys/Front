using InfoJoy.CommonUtility.Authentication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using static InfoJoy.CommonUtility.Authentication.AuthAPI;

namespace InfoJoy.WebUI
{
    public class AuthHelper
    {
        private string _Provider;
        public AuthHelper(string provider)
        {

            _Provider = provider;
        }

        public TokenResponse GetEmailIfRegistered(string code)
        {
            if (_Provider == "google")
            {
                var tokenResponse = AuthAPI.SignG(code);
                return tokenResponse;
            }
            else
            {

                var tokenResponse = AuthAPI.SignG(code);
                return tokenResponse;
            }
        }

    }
}
