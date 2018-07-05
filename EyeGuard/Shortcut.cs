using IWshRuntimeLibrary;
using System.IO;
using System;

namespace EyeGuard
{
	/// <summary>
	/// 创建快捷方式的类
	/// </summary>
	/// <remarks></remarks>
	public class ShortcutCreator
	{
		//需要引入IWshRuntimeLibrary，解决方案右键->添加->引用->引用管理器->搜索Windows Script Host Object Model

		/// <summary>
		/// 获取用户启动文件夹路径
		/// </summary>
		/// <returns></returns>
		public static string GetStartupFolderPath()
		{
			return Environment.GetFolderPath(Environment.SpecialFolder.Startup);
		}

		/// <summary>
		/// 获取快捷方式路径
		/// </summary>
		/// <param name="directory"></param>
		/// <param name="shortcutName"></param>
		/// <returns></returns>
		public static string GetShortcutPath(string directory, string shortcutName)
		{
			string shortcutPath = Path.Combine(directory, string.Format("{0}.lnk", shortcutName));
			return shortcutPath;
		}

		/// <summary>
		/// 判断快捷方式是否存在
		/// </summary>
		/// <param name="directory"></param>
		/// <param name="shortcutName"></param>
		/// <returns></returns>
		public static bool IsShortcutExists(string directory, string shortcutName)
		{
			string shortcutPath = GetShortcutPath(directory, shortcutName);
			return System.IO.File.Exists(shortcutPath);
		}

		/// <summary>
		/// 判断用户启动文件夹是否有快捷方式
		/// </summary>
		/// <param name="shortcutName"></param>
		/// <returns></returns>
		public static bool IsShortcutExistsOnStartup(string shortcutName)
		{
			string startup = GetStartupFolderPath();
			return IsShortcutExists(startup, shortcutName);
		}

		/// <summary>
		/// 创建快捷方式
		/// </summary>
		/// <param name="directory">快捷方式所处的文件夹</param>
		/// <param name="shortcutName">快捷方式名称</param>
		/// <param name="targetPath">目标路径</param>
		/// <param name="description">描述</param>
		/// <param name="iconLocation">图标路径，格式为"可执行文件或DLL路径, 图标编号"，
		/// 例如System.Environment.SystemDirectory + "\\" + "shell32.dll, 165"</param>
		/// <remarks></remarks>
		public static void CreateShortcut(string directory, string shortcutName, string targetPath,
			string description = null, string iconLocation = null)
		{
			if (!System.IO.Directory.Exists(directory))
			{
				System.IO.Directory.CreateDirectory(directory);
			}

			string shortcutPath = GetShortcutPath(directory, shortcutName);
			WshShell shell = new WshShell();
			IWshShortcut shortcut = (IWshShortcut)shell.CreateShortcut(shortcutPath);//创建快捷方式对象
			shortcut.TargetPath = targetPath;//指定目标路径
			shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);//设置起始位置
			shortcut.WindowStyle = 1;//设置运行方式，默认为常规窗口
			shortcut.Description = description;//设置备注
			shortcut.IconLocation = string.IsNullOrWhiteSpace(iconLocation) ? targetPath : iconLocation;//设置图标路径
			shortcut.Save();//保存快捷方式
		}

		/// <summary>
		/// 创建桌面快捷方式
		/// </summary>
		/// <param name="shortcutName">快捷方式名称</param>
		/// <param name="targetPath">目标路径</param>
		/// <param name="description">描述</param>
		/// <param name="iconLocation">图标路径，格式为"可执行文件或DLL路径, 图标编号"</param>
		/// <remarks></remarks>
		public static void CreateShortcutOnDesktop(string shortcutName, string targetPath,
			string description = null, string iconLocation = null)
		{
			string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
			CreateShortcut(desktop, shortcutName, targetPath, description, iconLocation);
		}

		/// <summary>
		/// 创建启动快捷方式
		/// </summary>
		/// <param name="shortcutName">快捷方式名称</param>
		/// <param name="targetPath">目标路径</param>
		/// <param name="description">描述</param>
		/// <param name="iconLocation">图标路径，格式为"可执行文件或DLL路径, 图标编号"</param>
		/// <remarks></remarks>
		public static void CreateShortcutOnStartup(string shortcutName, string targetPath,
			string description = null, string iconLocation = null)
		{
			string startup = GetStartupFolderPath();
			CreateShortcut(startup, shortcutName, targetPath, description, iconLocation);
		}

		/// <summary>
		/// 删除指定文件夹中的快捷方式
		/// </summary>
		/// <param name="directory"></param>
		/// <param name="shortcutName"></param>
		public static void DeleteShortcut(string directory, string shortcutName)
		{
			if (IsShortcutExists(directory, shortcutName))
			{
				string shortcutPath = GetShortcutPath(directory, shortcutName);
				System.IO.File.Delete(shortcutPath);
			}
		}

		/// <summary>
		/// 删除用户启动文件夹中的快捷方式
		/// </summary>
		/// <param name="shortcutName"></param>
		public static void DeleteShortcutOnStartup(string shortcutName)
		{
			string startup = GetStartupFolderPath();
			DeleteShortcut(startup, shortcutName);
		}

		public static string GetLaunchBatFilePath(string directory, string batFileName)
		{
			string batFilePath = Path.Combine(directory, string.Format("{0}.bat", batFileName));
			return batFilePath;
		}

		public static bool IsLaunchBatchFileExists(string directory, string batFileName)
		{
			string batFilePath = GetLaunchBatFilePath(directory, batFileName);
			return System.IO.File.Exists(batFilePath);
		}

		public static bool IsLaunchBatchFileExistsOnStartup(string batFileName)
		{
			string startup = GetStartupFolderPath();
			return IsLaunchBatchFileExists(startup, batFileName);
		}

		/// <summary>
		/// 创建启动批处理文件
		/// </summary>
		/// <param name="directory"></param>
		/// <param name="shortcutName"></param>
		public static void CreateLaunchBatchFile(string directory, string batFileName, string appPath)
		{
			string batFilePath = Path.Combine(directory, string.Format("{0}.bat", batFileName));
			string batContent = string.Format("start \"\" \"{0}\"", appPath);
			System.IO.File.WriteAllText(batFilePath, batContent);
		}

		/// <summary>
		/// 在用户启动文件夹创建启动批处理文件
		/// </summary>
		/// <param name="shortcutName"></param>
		public static void CreateLaunchBatchFileOnStartup(string batFileName, string appPath)
		{
			string startup = GetStartupFolderPath();
			CreateLaunchBatchFile(startup, batFileName, appPath);
		}

		/// <summary>
		/// 删除指定文件夹中的启动批处理文件
		/// </summary>
		/// <param name="directory"></param>
		/// <param name="shortcutName"></param>
		public static void DeleteLaunchBatchFile(string directory, string batFileName)
		{
			if (IsLaunchBatchFileExists(directory, batFileName))
			{
				string shortcutPath = GetShortcutPath(directory, batFileName);
				System.IO.File.Delete(shortcutPath);
			}
		}

		/// <summary>
		/// 删除用户启动文件夹中的启动批处理文件
		/// </summary>
		/// <param name="shortcutName"></param>
		public static void DeleteLaunchBatchFileOnStartup(string batFileName)
		{
			string startup = GetStartupFolderPath();
			DeleteLaunchBatchFile(startup, batFileName);
		}
	}
}