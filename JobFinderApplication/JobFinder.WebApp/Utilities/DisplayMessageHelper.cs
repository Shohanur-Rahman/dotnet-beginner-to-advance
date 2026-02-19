using Microsoft.AspNetCore.Mvc;

namespace JobFinder.WebApp.Utilities
{
    public class DisplayMessageHelper
    {
        public static string? GetOrSetSuccessMessage(Controller controller, string message, bool isSet)
        {
            if (isSet)
                controller.TempData["SuccessMessage"] = message;
            else
                return controller.TempData["SuccessMessage"]?.ToString();

            return null;
        }
        public static string? GetOrSetErrorMessage(Controller controller, string message, bool isSet)
        {
            if (isSet)
                controller.TempData["ErrorMessage"] = message;
            else
                return controller.TempData["ErrorMessage"]?.ToString();

            return null;
        }

        public static string? GetOrSetInfoMessage(Controller controller, string message, bool isSet)
        {
            if (isSet)
                controller.TempData["InfoMessage"] = message;
            else
                return controller.TempData["InfoMessage"]?.ToString();

            return null;
        }

        public static string? GetOrSetWarningMessage(Controller controller, string message, bool isSet)
        {
            if (isSet)
                controller.TempData["WarningMessage"] = message;
            else
                return controller.TempData["WarningMessage"]?.ToString();

            return null;
        }
    }
}
