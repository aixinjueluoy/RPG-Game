using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class FileDateHandler
{
    private string dateFilePath;
    private string dateFileName;

    private bool encryptDate=false;//是否加密
    private string codeWord = "fullmetalalchemist";
    public FileDateHandler(string _dateFilePath, string _dateFileName, bool _encryptDate)
    {
        this.dateFilePath = _dateFilePath;
        this.dateFileName = _dateFileName;
        this.encryptDate = _encryptDate;
    }
    public void Save(GameDate _date)
    {
        string fullPath = Path.Combine(dateFilePath, dateFileName);

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
            string dateToStore = JsonUtility.ToJson(_date, true);

            if (encryptDate)
            {
                dateToStore = EncryptDecrypt(dateToStore);
            }

            using (FileStream stream=new FileStream(fullPath,FileMode.Create))
            {
                using (StreamWriter writer=new StreamWriter(stream))
                {
                    writer.Write(dateToStore);
                }
            }
        }
        catch(Exception e)
        {
            Debug.Log("Error on try to save date to file: " + fullPath + "\n" + e);
        }
    }
    public GameDate Load()
    {
        string fullPath = Path.Combine(dateFilePath, dateFileName);
        GameDate loadDate = null;

        if(File.Exists(fullPath))
        {
            try
            {
                string dateToLoad = "";

                using (FileStream stream = new FileStream(fullPath, FileMode.Open))
                {
                    using(StreamReader reader=new StreamReader(stream))
                    {
                        dateToLoad = reader.ReadToEnd();
                    }
                }
                if (encryptDate)
                    dateToLoad = EncryptDecrypt(dateToLoad);
                loadDate = JsonUtility.FromJson<GameDate>(dateToLoad);
            }
            catch
            {

            }
        }

        return loadDate;
    }
    public void Delete()
    {
        string fullPath = Path.Combine(dateFilePath, dateFileName);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }
    private string EncryptDecrypt(string _date)//加密和解密
    {
        string modifiedDate = "";

        for (int i=0;i<_date.Length;i++)
        {
            modifiedDate += (char)(_date[i] ^ codeWord[i%codeWord.Length]);//j^g=1 =>  j^1=g  g1=j
        }
        return modifiedDate;
    }
}
