using System.Security.Permissions;
using BepInEx;

#pragma warning disable CS0618 // SecurityAction.RequestMinimum is obsolete. However, this does not apply to the mod, which still needs it. Suppress the warning indicating that it is obsolete.
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace SevenRedSuns
{
	[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
	public class SevenRedSunsPlugin : BaseUnityPlugin
	{
		public const string PLUGIN_GUID = "worshipthesun.sevenredsuns";
		public const string PLUGIN_NAME = "Spearmaster Expansion: Sunburn";
		public const string PLUGIN_VERSION = "0.0.0";

		private void Awake()
		{
			Logger.LogInfo($"Hello Rain World from {PLUGIN_NAME}!");
		}
	}
}
