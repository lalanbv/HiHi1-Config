using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEditor;
using ExcelDataReader;
using System;
using System.Data;

namespace Fox.BinaryConfig
{
    public class Config_CShapeGenerate : EditorWindow
    {
        [MenuItem("Tools/Excel Config Generate", false, 20)]
        public static void ShowWnd()
        {
            Config_CShapeGenerate wnd = EditorWindow.GetWindow<Config_CShapeGenerate>();
            LoadSetting();
            wnd.Show();
        }

        private static string m_strCSTemplate = ""; // C#模版文件
        private static string m_strExcelPath = ""; // excel文件路径
        private static string m_strCShapeOutput = ""; // C#文件输出路径
        private static string m_strBinaryOutput = ""; // 二进制序列化文件输出路径

        private static string m_strSettingPath = null;

        private static string STR_SETTING_PATH
        {
            get
            {
                if (string.IsNullOrEmpty(m_strSettingPath))
                {
                    m_strSettingPath = Path.Combine(Application.dataPath, "FoxBinaryConfig", "fox_binary_config_setting.cfg");
                }

                return m_strSettingPath;
            }
        }

        /// <summary>
        /// 保存工具填写的路径信息
        /// </summary>
        private void SaveSetting()
        {
            StringBuilder strBuilder = new StringBuilder();
            strBuilder.AppendLine(m_strCSTemplate);
            strBuilder.AppendLine(m_strExcelPath);
            strBuilder.AppendLine(m_strCShapeOutput);
            strBuilder.AppendLine(m_strBinaryOutput);
            File.WriteAllText(STR_SETTING_PATH, strBuilder.ToString(), Encoding.UTF8);
        }

        /// <summary>
        /// 加载工具的保存信息
        /// </summary>
        public static void LoadSetting()
        {
            if (!File.Exists(STR_SETTING_PATH))
            {
                return;
            }

            string[] arrLines = File.ReadAllLines(STR_SETTING_PATH, Encoding.UTF8);
            m_strCSTemplate = arrLines[0];
            m_strExcelPath = arrLines[1];
            m_strCShapeOutput = arrLines[2];
            m_strBinaryOutput = arrLines[3];
        }

        //EditorUtility.OpenFolderPanel("");
        private GUILayoutOption BTN_WIDTH = GUILayout.Width(60);
        private GUILayoutOption LABEL_WIDTH = GUILayout.Width(120);

        private void OnGUI()
        {
            m_strCSTemplate = ChooseField("模版文件路径", m_strCSTemplate, true);
            m_strExcelPath = ChooseField("配置文件路径", m_strExcelPath, false);
            m_strCShapeOutput = ChooseField("C#脚本输出", m_strCShapeOutput, false);
            m_strBinaryOutput = ChooseField("二进制配置文件输出", m_strBinaryOutput, false);

            if (GUILayout.Button("别怕,戳戳看这个按钮?大不了电脑爆炸咯!"))
            {
                SaveSetting();
                DoGenerate(m_strCSTemplate, m_strExcelPath, m_strCShapeOutput, m_strBinaryOutput);
                EditorUtility.DisplayDialog("ConfigGenerate", "编译流程完成,确认Console没有报错", "ok");
            }
        }

        private string ChooseField(string strName, string strPath, bool isFile)
        {
            EditorGUILayout.BeginHorizontal();

            EditorGUILayout.LabelField(strName, LABEL_WIDTH);
            strPath = EditorGUILayout.TextField(strPath);
            if (GUILayout.Button("s", BTN_WIDTH))
            {
                if (isFile)
                {
                    strPath = PathUtil.OpenFilePanel(strName, strPath);
                }
                else
                {
                    strPath = PathUtil.OpenFolderPanel(strName, strPath);
                }
            }

            EditorGUILayout.EndHorizontal();

            return strPath;
        }

        //---------------------------------------------------------------------------------------------------

        private static string m_strTemplateData = null;

        public static void DoGenerate()
        {
            string strTemplate = PathUtil.TransFullPath(m_strCSTemplate);
            string strConfigPath = PathUtil.TransFullPath(m_strExcelPath);
            string strCShapeTo = PathUtil.TransFullPath(m_strCShapeOutput);
            string strBinaryTo = PathUtil.TransFullPath(m_strBinaryOutput);
            DoGenerate(strTemplate, strConfigPath, strCShapeTo, strBinaryTo);
        }

        public static void DoGenerate(string strTemplate, string strConfigPath, string strCShapeTo, string strBinaryTo)
        {
            strTemplate = PathUtil.TransFullPath(strTemplate);
            strConfigPath = PathUtil.TransFullPath(strConfigPath);
            strCShapeTo = PathUtil.TransFullPath(strCShapeTo);
            strBinaryTo = PathUtil.TransFullPath(strBinaryTo);

            //获取所有excel文件路径
            string[] arrConfigPath = Directory.GetFiles(strConfigPath, "*.xlsx", SearchOption.AllDirectories);
            int nCount = arrConfigPath.Length;
            if (nCount == 0)
            {
                Debug.LogError("no xlsx in : " + strConfigPath);
                return;
            }

            // 创建输出目录路径
            if (!Directory.Exists(strCShapeTo))
            {
                Directory.CreateDirectory(strCShapeTo);
            }

            if (!Directory.Exists(strBinaryTo))
            {
                Directory.CreateDirectory(strBinaryTo);
            }

            // 模版文件
            m_strTemplateData = File.ReadAllText(strTemplate, Encoding.UTF8);

            // 开始逐个配置文件进行操作
            for (int i = 0; i < nCount; i++)
            {
                string strOnePath = arrConfigPath[i];
                string strFileName = Path.GetFileNameWithoutExtension(strOnePath);
                if (strFileName.StartsWith("~"))
                {
                    continue;
                }

                bool isOnlyCShape = strFileName.EndsWith("-");
                bool isOnlyData = strFileName.EndsWith("=");
                if (isOnlyCShape || isOnlyData)
                {
                    strFileName = strFileName.Remove(strFileName.Length - 1);
                }

                Debug.Log("Parse : " + strOnePath);

                ConfigOne one = new ConfigOne(strOnePath); // excel解析

                string strClassName = "config_" + strFileName; // C#文件名字

                if (!isOnlyCShape)
                {
                    // 写入二进制序列化文件
                    byte[] byteBinary = one.GenerateBinary(); // 二进制数据组装
                    string strBinaryTo_Full = Path.Combine(strBinaryTo, strClassName);
                    File.WriteAllBytes(strBinaryTo_Full, byteBinary);
                    Debug.Log("Binary : " + strBinaryTo_Full);
                }

                if (!isOnlyData)
                {
                    // 写入C#解析文件
                    string strCSData = GenerateCode(strClassName, one.ListDatas);
                    string strCShapeTo_Full = Path.Combine(strCShapeTo, strClassName + ".cs");
                    File.WriteAllText(strCShapeTo_Full, strCSData, Encoding.UTF8);
                    Debug.Log("C# : " + strCShapeTo_Full);
                }
            }
        }

        private static string TAB2 = "            "; // 写入C#配置文件的缩进
        private static string TAB3 = "                "; // 写入C#配置文件的缩进

        private static string GenerateCode(string strName, List<ConfigOne.VariableInfo> list)
        {
            string strData = m_strTemplateData.Replace("<-class->", strName);

            StringBuilder strBuilderVariable = new StringBuilder();
            StringBuilder strBuilderParseline = new StringBuilder();

            int nCount = list.Count;
            for (int i = 0; i < nCount; i++)
            {
                var item = list[i];

                //组装变量区内容
                strBuilderVariable.Append(TAB2);
                strBuilderVariable.Append("public ");
                strBuilderVariable.Append(SwitchStringType(item.m_type));
                strBuilderVariable.Append(" ");
                strBuilderVariable.Append(item.m_strName);
                strBuilderVariable.Append(" = ");
                strBuilderVariable.Append(SwitchDefaultValue(item.m_type));
                strBuilderVariable.Append("; //");
                strBuilderVariable.AppendLine(item.m_strDes);

                // 组装解析区内容
                strBuilderParseline.Append(TAB3);
                strBuilderParseline.Append(item.m_strName);
                strBuilderParseline.Append(" = ");
                strBuilderParseline.AppendLine(SwitchParseWord(item.m_type));
            }

            // 根据替换符 替换模版上的区域内容
            strData = strData.Replace("<-variable->", strBuilderVariable.ToString());
            strData = strData.Replace("<-parseline->", strBuilderParseline.ToString());

            // 默认配置表的第一列作为唯一ID
            strData = strData.Replace("<-keyt->", SwitchStringType(list[0].m_type));
            strData = strData.Replace("<-keyv->", list[0].m_strName);

            return strData;
        }

        private static string SwitchDefaultValue(ConfigEditorVariableType str)
        {
            switch (str)
            {
                case ConfigEditorVariableType.v_byte:
                case ConfigEditorVariableType.v_int:
                case ConfigEditorVariableType.v_long:
                    return "0";
                case ConfigEditorVariableType.v_float:
                    return "0.0f";
                case ConfigEditorVariableType.v_string:
                    return "null";
                case ConfigEditorVariableType.v_bool:
                    return "false";
                default:
                    return "null";
            }
        }

        private static string SwitchStringType(ConfigEditorVariableType str)
        {
            switch (str)
            {
                case ConfigEditorVariableType.v_byte:
                    return "byte";
                case ConfigEditorVariableType.v_int:
                    return "int";
                case ConfigEditorVariableType.v_float:
                    return "float";
                case ConfigEditorVariableType.v_string:
                    return "string";
                case ConfigEditorVariableType.v_bool:
                    return "bool";
                case ConfigEditorVariableType.v_long:
                    return "long";
                default:
                    return "string";
            }
        }

        private static string SwitchParseWord(ConfigEditorVariableType str)
        {
            switch (str)
            {
                case ConfigEditorVariableType.v_byte:
                    return "buffer.ReadByte();";
                case ConfigEditorVariableType.v_int:
                    return "buffer.ReadInt();";
                case ConfigEditorVariableType.v_float:
                    return "buffer.ReadFloat();";
                case ConfigEditorVariableType.v_string:
                    return "buffer.ReadString();";
                case ConfigEditorVariableType.v_bool:
                    return "buffer.ReadBool();";
                case ConfigEditorVariableType.v_long:
                    return "buffer.ReadInt64();";
                default:
                    return null;
            }
        }

        public static ConfigEditorVariableType SwitchVariableType(string str)
        {
            switch (str)
            {
                case "byte":
                    return ConfigEditorVariableType.v_byte;
                case "int":
                    return ConfigEditorVariableType.v_int;
                case "float":
                    return ConfigEditorVariableType.v_float;
                case "string":
                    return ConfigEditorVariableType.v_string;
                case "bool":
                    return ConfigEditorVariableType.v_bool;
                case "long":
                    return ConfigEditorVariableType.v_long;
                default:
                    return ConfigEditorVariableType.None;
            }
        }
    }

    public enum ConfigEditorVariableType
    {
        None,

        v_byte,
        v_int,
        v_float,
        v_string,
        v_bool,
        v_long,
    }

    public class ConfigOne
    {
        // 单列变量的头信息
        public class VariableInfo
        {
            public ConfigEditorVariableType m_type = ConfigEditorVariableType.v_bool; // 数据类型
            public string m_strName = null; // 变量名
            public string m_strDes = null; // 描述 注释
        }

        public string m_strName = null; // 配置文件名
        public List<VariableInfo> ListDatas = new List<VariableInfo>(); // 变量信息
        public List<List<string>> ListValues = new List<List<string>>(); // 变量值,默认excel里都是字符串类型

        private List<string> m_listCShapeKeyWord = new List<string>() { "private", "public", "protect", "class", "struct" };

        /// <summary>
        /// 构造解析
        /// </summary>
        public ConfigOne(string strFilePath)
        {
            m_strName = Path.GetFileNameWithoutExtension(strFilePath);

            //excel解析
            FileStream stream = File.Open(strFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            IExcelDataReader excelReader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            DataSet result = excelReader.AsDataSet();

            var data = result.Tables[0];
            int nCol = data.Columns.Count;
            int nRow = data.Rows.Count;
            // 这里解析的顺序，可以理解为主要是循环列,解析第一列的时候，创建所有数据结构，然后向右循环列，把每一列的数据填入行数据
            for (int c = 0; c < nCol; c++)
            {
                VariableInfo title = null;
                for (int r = 0; r < nRow; r++)
                {
                    string strValue = data.Rows[r][c].ToString();
                    bool isEmpty = false;
                    switch (r)
                    {
                        case 0: // 描述注释
                            if (string.IsNullOrEmpty(strValue))
                            {
                                isEmpty = true;
                                break;
                            }

                            title = new VariableInfo();
                            ListDatas.Add(title);
                            title.m_strDes = strValue;
                            break;
                        case 1: // 变量名
                            if (m_listCShapeKeyWord.Contains(strValue))
                            {
                                strValue = "v" + strValue;
                            }

                            title.m_strName = strValue;
                            break;
                        case 2: // 变量类型
                            title.m_type = Config_CShapeGenerate.SwitchVariableType(strValue);
                            break;
                        case 3: // 预留行
                            break;
                        default: // 具体数据
                            List<string> list = null;
                            int nListIndex = r - 4;
                            if (nListIndex >= ListValues.Count)
                            {
                                list = new List<string>();
                                ListValues.Add(list);
                            }
                            else
                            {
                                list = ListValues[nListIndex];
                            }

                            list.Add(strValue);
                            break;
                    }

                    if (isEmpty)
                    {
                        break;
                    }
                }
            }
        }

        //---------------------------------

        public byte[] GenerateBinary()
        {
            m_listBinary.Clear();
            int nCount = ListValues.Count;
            WriteUShort((ushort)nCount);
            for (int i = 0; i < nCount; i++)
            {
                List<string> arrDatas = ListValues[i];
                for (int j = 0; j < arrDatas.Count; j++)
                {
                    var title = ListDatas[j];
                    string strValue = ListValues[i][j];
                    try
                    {
                        switch (title.m_type)
                        {
                            case ConfigEditorVariableType.v_byte:
                                if (string.IsNullOrEmpty(strValue))
                                {
                                    WriteByte(0);
                                }
                                else
                                {
                                    WriteByte(Convert.ToByte(strValue));
                                }

                                break;
                            case ConfigEditorVariableType.v_int:
                                if (string.IsNullOrEmpty(strValue))
                                {
                                    WriteInt(0);
                                }
                                else
                                {
                                    WriteInt(Convert.ToInt32(strValue));
                                }

                                break;
                            case ConfigEditorVariableType.v_float:
                                if (string.IsNullOrEmpty(strValue))
                                {
                                    WriteFloat(0);
                                }
                                else
                                {
                                    WriteFloat((float)Convert.ToDouble(strValue));
                                }

                                break;
                            case ConfigEditorVariableType.v_string:
                                if (string.IsNullOrEmpty(strValue))
                                {
                                    WriteString(null);
                                }
                                else
                                {
                                    WriteString(strValue);
                                }

                                break;
                            case ConfigEditorVariableType.v_bool:
                                if (string.IsNullOrEmpty(strValue))
                                {
                                    WriteBool(false);
                                }
                                else
                                {
                                    WriteBool(strValue == "1");
                                }

                                break;
                            case ConfigEditorVariableType.v_long:
                                if (string.IsNullOrEmpty(strValue))
                                {
                                    WriteInt64(0);
                                }
                                else
                                {
                                    WriteInt64(Convert.ToInt64(strValue));
                                }

                                break;
                            default:
                                break;
                        }
                    }
                    catch
                    {
                        Debug.LogError("has error word, turn to string type. " + strValue + "(" + title.m_type + ") in " + m_strName);
                        title.m_type = ConfigEditorVariableType.v_string;
                        WriteString(strValue);
                    }
                }
            }

            return m_listBinary.ToArray();
        }

        private List<byte> m_listBinary = new List<byte>();

        public void WriteBool(bool bValue)
        {
            byte num = 0;
            if (bValue)
            {
                num = 1;
            }

            WriteByte(num);
        }

        public void WriteByte(byte bValue)
        {
            m_listBinary.Add(bValue);
        }

        public void WriteBytes(byte[] nValue)
        {
            m_listBinary.AddRange(nValue);
        }

        public void WriteFloat(float fValue)
        {
            byte[] bytes = BitConverter.GetBytes(fValue);
            if (BitConverter.IsLittleEndian)
            {
                bytes = TypeConvert.ReverseBytes(bytes);
            }

            WriteBytes(bytes);
        }

        public void WriteInt(int nValue)
        {
            byte[] bytes = BitConverter.GetBytes(nValue);
            if (BitConverter.IsLittleEndian)
            {
                bytes = TypeConvert.ReverseBytes(bytes);
            }

            WriteBytes(bytes);
        }

        public void WriteInt64(long nValue)
        {
            byte[] bytes = BitConverter.GetBytes(nValue);
            if (BitConverter.IsLittleEndian)
            {
                bytes = TypeConvert.ReverseBytes(bytes);
            }

            WriteBytes(bytes);
        }

        public void WriteShort(short nValue)
        {
            byte[] bytes = BitConverter.GetBytes(nValue);
            if (BitConverter.IsLittleEndian)
            {
                bytes = TypeConvert.ReverseBytes(bytes);
            }

            WriteBytes(bytes);
        }

        public void WriteString(string strValue)
        {
            if (string.IsNullOrEmpty(strValue))
            {
                WriteUShort(0);
                return;
            }

            byte[] bytes = Encoding.UTF8.GetBytes(strValue);
            if (BitConverter.IsLittleEndian)
            {
                bytes = TypeConvert.ReverseBytes(bytes);
            }

            int length = bytes.Length;
            if (length > 0)
            {
                WriteUShort((ushort)length);
                WriteBytes(bytes);
            }
            else
            {
                WriteUShort(0);
            }
        }

        public void WriteUInt(uint nUValue)
        {
            byte[] bytes = BitConverter.GetBytes(nUValue);
            if (BitConverter.IsLittleEndian)
            {
                bytes = TypeConvert.ReverseBytes(bytes);
            }

            WriteBytes(bytes);
        }

        public void WriteUShort(ushort nUValue)
        {
            byte[] bytes = BitConverter.GetBytes(nUValue);
            if (BitConverter.IsLittleEndian)
            {
                bytes = TypeConvert.ReverseBytes(bytes);
            }

            WriteBytes(bytes);
        }
    }
}