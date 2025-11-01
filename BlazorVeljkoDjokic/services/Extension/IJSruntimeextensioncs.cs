using Microsoft.JSInterop;

namespace BlazorVeljkoDjokic.services.Extension
{
    public static class IJSruntimeextensioncs
    {
        public static async Task ToastrSucces(this IJSRuntime js, string message)
        {
            await js.InvokeVoidAsync("ShowToastr","success", message);
        }


        public static async Task ToastrError(this IJSRuntime js, string message)
        {
            await js.InvokeVoidAsync("ShowToastr","error", message);
        }

    }
}
