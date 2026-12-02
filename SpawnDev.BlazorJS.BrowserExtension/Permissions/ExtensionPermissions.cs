using System.Text.Json.Serialization;

namespace SpawnDev.BlazorJS.BrowserExtension
{
    /// <summary>
    /// permissions.Permissions: named API permissions and host origin patterns.<br/>
    /// https://developer.chrome.com/docs/extensions/reference/api/permissions#type-Permissions
    /// </summary>
    public class ExtensionPermissions
    {
        /// <summary>
        /// API permission names, e.g. "offscreen", "storage". Left out of the JS object when null: the browser rejects
        /// a null array.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[]? Permissions { get; set; }
        /// <summary>
        /// Host match patterns, e.g. "https://*.example.com/*". Left out of the JS object when null.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string[]? Origins { get; set; }
    }
}
