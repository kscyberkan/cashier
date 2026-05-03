using Database.Model;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine.Networking;


public static class API
{
    public class ErrorMessage
    {
        public string message;
    }

    public class APIResponse<T>
    {
        public bool success;
        public int code;
        public T data;
        public ErrorMessage error;
    }

    public static class Customer
    {
        private const string VERSION = "v1";
        private const string MODULE_NAME = "customer";

        public class MenuItemResponse
        {
            public List<MenuItem> items;
            public int? currentPage;
            public int? rowPerPage;
            public int? maxPage;
        }

        public static async Task<APIResponse<MenuItemResponse>> GetMenu(int? page = null, int? rowPerPage = null, int? categoryId = null)
        {
            try
            {
                object data = new
                {
                    page,
                    rowPerPage,
                    categoryId
                };

                DownloadHandler result = await Post(Helper.PathCombine(Config.SERVER_HOST, "api", VERSION, MODULE_NAME, "user/get_menu"), JsonConvert.SerializeObject(data, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                }));

                return JsonConvert.DeserializeObject<APIResponse<MenuItemResponse>>(result.text);
            }
            catch (Exception e)
            {
                UIDialog.Show(e.Message);
                return null;
            }
        }

        public class MenuItemCategoryResponse
        {
            public List<MenuItemCategory> items;
            public int? currentPage;
            public int? rowPerPage;
            public int? maxPage;
        }

        public static async Task<APIResponse<MenuItemCategoryResponse>> GetMenuCategory(int? page, int? rowPerPage)
        {
            try
            {
                object data = new
                {
                    page,
                    rowPerPage
                };

                DownloadHandler result = await Post(Helper.PathCombine(Config.SERVER_HOST, "api", VERSION, MODULE_NAME, "user/get_menu_category"), JsonConvert.SerializeObject(data, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                }));

                return JsonConvert.DeserializeObject<APIResponse<MenuItemCategoryResponse>>(result.text);
            }
            catch (Exception e)
            {
                UIDialog.Show(e.Message);
                return null;
            }
        }

        public class OrderResponse
        {
            public List<Order> items;
            public int? currentPage;
            public int? rowPerPage;
            public int? maxPage;
        }

        public static async Task<APIResponse<OrderResponse>> GetOrder(int userId, int? page = null, int? rowPerPage = null)
        {
            try
            {
                object data = new
                {
                    userId,
                    page,
                    rowPerPage
                };

                DownloadHandler result = await Post(Helper.PathCombine(Config.SERVER_HOST, "api", VERSION, MODULE_NAME, "user/get_order"), JsonConvert.SerializeObject(data, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                }));

                return JsonConvert.DeserializeObject<APIResponse<OrderResponse>>(result.text);
            }
            catch (Exception e)
            {
                UIDialog.Show(e.Message);
                return null;
            }
        }

        public static async Task<APIResponse<UserPay>> GetUserPay(int userId)
        {
            try
            {
                object data = new
                {
                    userId,
                };

                DownloadHandler result = await Post(Helper.PathCombine(Config.SERVER_HOST, "api", VERSION, MODULE_NAME, "user/get_user_pay"), JsonConvert.SerializeObject(data, new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore
                }));

                return JsonConvert.DeserializeObject<APIResponse<UserPay>>(result.text);
            }
            catch (Exception e)
            {
                UIDialog.Show(e.Message);
                return null;
            }
        }

        public static async Task<APIResponse<double>> GetUserPayDifference(int userId)
        {
            try
            {
                object data = new
                {
                    userId,
                };

                DownloadHandler result = await Post(Helper.PathCombine(Config.SERVER_HOST, "api", VERSION, MODULE_NAME, "user/get_difference"), JsonConvert.SerializeObject(data));

                return JsonConvert.DeserializeObject<APIResponse<double>>(result.text);
            }
            catch (Exception e)
            {
                UIDialog.Show(e.Message);
                return null;
            }
        }

        public static async Task<APIResponse<UserPay>> AddUserPay(int userId, double amount)
        {
            try
            {
                object data = new
                {
                    userId,
                    amount
                };

                DownloadHandler result = await Post(Helper.PathCombine(Config.SERVER_HOST, "api", VERSION, MODULE_NAME, "user/add_user_pay"), JsonConvert.SerializeObject(data));

                return JsonConvert.DeserializeObject<APIResponse<UserPay>>(result.text);
            }
            catch (Exception e)
            {
                UIDialog.Show(e.Message);
                return null;
            }
        }
    }

    private static async Task<DownloadHandler> Post(string uri, byte[] data)
    {
        UnityWebRequest webRequest = new UnityWebRequest(uri, "POST");
        webRequest.uploadHandler = new UploadHandlerRaw(data);
        webRequest.downloadHandler = new DownloadHandlerBuffer();
        webRequest.SetRequestHeader("Content-Type", "application/octet-stream");

        await webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError ||
            webRequest.result == UnityWebRequest.Result.ProtocolError)
        {
            throw new Exception("Error: " + webRequest.error);
        }
        else
        {
            return webRequest.downloadHandler;
        }
    }

    private static async Task<DownloadHandler> Post(string uri, string data)
    {
        UnityWebRequest webRequest = new UnityWebRequest(uri, "POST");
        byte[] jsonToSend = new System.Text.UTF8Encoding().GetBytes(data);
        webRequest.uploadHandler = new UploadHandlerRaw(jsonToSend);
        webRequest.downloadHandler = new DownloadHandlerBuffer();
        webRequest.SetRequestHeader("Content-Type", "application/json");

        await webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError ||
            webRequest.result == UnityWebRequest.Result.ProtocolError)
        {
            if (webRequest.downloadHandler.text.Length > 0) return webRequest.downloadHandler;
            throw new Exception("Error: " + webRequest.error);
        }
        else
        {
            return webRequest.downloadHandler;
        }
    }

    private static async Task<DownloadHandler> Get(string uri)
    {
        UnityWebRequest webRequest = new UnityWebRequest(uri, "GET");
        webRequest.downloadHandler = new DownloadHandlerBuffer();

        await webRequest.SendWebRequest();

        if (webRequest.result == UnityWebRequest.Result.ConnectionError ||
            webRequest.result == UnityWebRequest.Result.ProtocolError)
        {
            throw new Exception("Error: " + webRequest.error);
        }
        else
        {
            return webRequest.downloadHandler;
        }
    }
}
