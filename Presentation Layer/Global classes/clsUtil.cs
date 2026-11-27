using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

namespace PresentationLayer
{
    public class clsUtil
    {
        public static string GenerateGUID()
        {
            return Guid.NewGuid().ToString("N");
        }

        public static string ReplaceFileNameWithGUID(string sourceFile)
        {
            FileInfo fileInfo = new FileInfo(sourceFile);

            string Extension = fileInfo.Extension;          

            return  GenerateGUID() + Extension;

        }

        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {

            if(!Directory.Exists(FolderPath))
            {

                try
                {
                    Directory.CreateDirectory(FolderPath);
                    return true;
                }
                catch (Exception ex) 
                {
                    MessageBox.Show("Error creating folder: " + ex.Message);
                    return false;
                }
            }

            return true;
        }



        public static bool CopyImageToProjectImageFile(ref string SourceFile)
        {
            string DestinationFolder = "D:\\DVLD-People-Images\\";

            if(!CreateFolderIfDoesNotExist(DestinationFolder))
                return false;

            string DestinationFile = DestinationFolder + ReplaceFileNameWithGUID(SourceFile);

                
            try
            {
                File.Copy(SourceFile, DestinationFile);
            }

            catch
            {
               MessageBox.Show("Error Copying Image File" , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;

            }

            SourceFile = DestinationFile;
            return true;
          
        }
    }
}
