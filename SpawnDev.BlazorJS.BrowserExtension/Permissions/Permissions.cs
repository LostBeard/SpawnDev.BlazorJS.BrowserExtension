using Microsoft.JSInterop;

namespace SpawnDev.BlazorJS.BrowserExtension
{
    /// <summary>
    /// The permissions API: check, request at run time and give up OPTIONAL permissions (the manifest's
    /// "optional_permissions" / "optional_host_permissions").<br/>
    /// A permission only a rarely used feature needs belongs in optional_permissions and is requested when the user turns
    /// that feature on: the install prompt stays smaller and a store review does not see a permission the default
    /// configuration never uses.<br/>
    /// <see cref="Request"/> must be called while handling a user gesture (a click) in an extension page or popup; it
    /// rejects otherwise. It is not available in content scripts.<br/>
    /// https://developer.chrome.com/docs/extensions/reference/api/permissions<br/>
    /// https://developer.mozilla.org/docs/Mozilla/Add-ons/WebExtensions/API/permissions
    /// </summary>
    public class Permissions : JSObject
    {
        /// <summary>
        /// Deserialization constructor
        /// </summary>
        public Permissions(IJSInProcessObjectReference _ref) : base(_ref) { }
        /// <summary>
        /// True when the extension currently has ALL of the given permissions and origins.
        /// </summary>
        public Task<bool> Contains(ExtensionPermissions permissions) => JSRef!.CallAsync<bool>("contains", permissions);
        /// <summary>
        /// Every permission and origin the extension has now (required and granted optional ones).
        /// </summary>
        public Task<ExtensionPermissions> GetAll() => JSRef!.CallAsync<ExtensionPermissions>("getAll");
        /// <summary>
        /// Asks the user for optional permissions and origins (shows a prompt unless they are already granted). Resolves
        /// true when granted. Must run during a user gesture; every requested item must be declared in the manifest's
        /// optional_permissions / optional_host_permissions.
        /// </summary>
        public Task<bool> Request(ExtensionPermissions permissions) => JSRef!.CallAsync<bool>("request", permissions);
        /// <summary>
        /// Gives up optional permissions and origins. Resolves true when they were removed. Required (manifest
        /// "permissions") ones cannot be removed.
        /// </summary>
        public Task<bool> Remove(ExtensionPermissions permissions) => JSRef!.CallAsync<bool>("remove", permissions);
        #region Events
        /// <summary>
        /// Fired when the extension gains permissions or origins.
        /// </summary>
        public ActionEvent<ExtensionPermissions> OnAdded { get => JSRef!.Get<ActionEvent<ExtensionPermissions>>("onAdded"); set { } }
        /// <summary>
        /// Fired when the extension loses permissions or origins.
        /// </summary>
        public ActionEvent<ExtensionPermissions> OnRemoved { get => JSRef!.Get<ActionEvent<ExtensionPermissions>>("onRemoved"); set { } }
        #endregion
    }
}
