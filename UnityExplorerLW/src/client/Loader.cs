using LICC;
using LogicAPI.Client;
using LogicLog;
using UnityEngine;
using UnityExplorer;

namespace FoxFireFive.UnityExplorerLW.Client
{
	public class Loader : ClientMod
	{
		public static ILogicLogger Log;
		public static bool toggle = false;

		protected override void Initialize()
		{
			Log = Logger;
		}

		[Command("start_ue", Description = "Starts UnityExplorer. You have to reboot the game to turn it off.", Hidden = false)]
		public static void StartUE()
		{
			if (ExplorerStandalone.Instance != null)
			{
				Log.Info("A UE instance already exists.");
				return;
			}

			ExplorerStandalone.CreateInstance();
			ExplorerStandalone.OnLog += UELog;
		}

		public static void UELog(string message, LogType type)
		{
			switch (type)
			{
				case LogType.Error:
					Log.Error(message);
					break;

				case LogType.Assert:
					Log.Error(message);
					break;

				case LogType.Warning:
					Log.Warn(message);
					break;

				case LogType.Log:
					Log.Info(message);
					break;

				case LogType.Exception:
					Log.Exception(new(message));
					break;

				default:
					break;
			}
		}
	}
}