using Microsoft.JSInterop;
using PSchool.Web.Models;

namespace PSchool.Web.Common
{
    public class AlertService
    {
        private readonly IJSRuntime _js;

        public AlertService(IJSRuntime js)
        {
            _js = js;
        }

        public async Task ShowSuccess(string title, string message)
        {
            await _js.InvokeVoidAsync("alertService.show", "success", title, message);
        }

        public async Task ShowError(string title, string message)
        {
            await _js.InvokeVoidAsync("alertService.show", "error", title, message);
        }
        public async Task<bool> ShowConfirm(string title, string text, string confirmButtonText = "Yes, delete it!")
        {
            return await _js.InvokeAsync<bool>("alertService.showConfirm", title, text, confirmButtonText);
        }

        public async Task HandleResponse<T>(GeneralResponse<T> response)
        {
            if (response.Success)
            {
                await ShowSuccess("Success!", response.Message ?? "Operation completed successfully.");
            }
            else
            {
                string detailedMessage = response.Message ?? "An unknown error occurred.";

                if (response.Message != null )
                {
                    detailedMessage += "<br/>" + response.Message + "<br/>";
                }

                await ShowError("Operation Failed!", detailedMessage);
            }
        }
    }
}
