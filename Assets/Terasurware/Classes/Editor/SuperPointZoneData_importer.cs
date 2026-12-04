using UnityEngine;
using System.Collections;
using System.IO;
using UnityEditor;
using System.Xml.Serialization;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

public class SuperPointZoneData_importer : AssetPostprocessor {
	private static readonly string filePath = "Assets/Normal/MasterData/SuperPointZoneData.xlsx";
	private static readonly string exportPath = "Assets/Normal/MasterData/SuperPointZoneData.asset";
	private static readonly string[] sheetNames = { "LotteryPointFocusZoneMasterData", };
	
	static void OnPostprocessAllAssets (string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
	{
		foreach (string asset in importedAssets) {
			if (!filePath.Equals (asset))
				continue;
				
			Entity_SuperPointZoneMasterData data = (Entity_SuperPointZoneMasterData)AssetDatabase.LoadAssetAtPath (exportPath, typeof(Entity_SuperPointZoneMasterData));
			if (data == null) {
				data = ScriptableObject.CreateInstance<Entity_SuperPointZoneMasterData> ();
				AssetDatabase.CreateAsset ((ScriptableObject)data, exportPath);
				data.hideFlags = HideFlags.NotEditable;
			}
			
			data.sheets.Clear ();
			using (FileStream stream = File.Open (filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)) {
				IWorkbook book = null;
				if (Path.GetExtension (filePath) == ".xls") {
					book = new HSSFWorkbook(stream);
				} else {
					book = new XSSFWorkbook(stream);
				}
				
				foreach(string sheetName in sheetNames) {
					ISheet sheet = book.GetSheet(sheetName);
					if( sheet == null ) {
						Debug.LogError("[QuestData] sheet not found:" + sheetName);
						continue;
					}

					Entity_SuperPointZoneMasterData.Sheet s = new Entity_SuperPointZoneMasterData.Sheet ();
					s.name = sheetName;
				
					for (int i=1; i<= sheet.LastRowNum; i++) {
						IRow row = sheet.GetRow (i);
						ICell cell = null;
						
						Entity_SuperPointZoneMasterData.Param p = new Entity_SuperPointZoneMasterData.Param ();
						
					cell = row.GetCell(0); p.normalState = (cell == null ? "" : cell.StringCellValue);
					cell = row.GetCell(1); p.hitRole = (cell == null ? "" : cell.StringCellValue);
					cell = row.GetCell(2); p.hitRate = (int)(cell == null ? 0 : cell.NumericCellValue);
						s.list.Add (p);
					}
					data.sheets.Add(s);
				}
			}

			ScriptableObject obj = AssetDatabase.LoadAssetAtPath (exportPath, typeof(ScriptableObject)) as ScriptableObject;
			EditorUtility.SetDirty (obj);
		}
	}
}
