using System;
using System.Collections.Generic;
using System.IO;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace MedicalRecord.Bussiness_Logic
{
    public static class PdfMergeUtil
    {
        /// <summary>
        /// Merges multiple PDF files into a single output PDF document in the specified order.
        /// </summary>
        /// <param name="sourceFiles">List of source PDF file paths in desired merge sequence.</param>
        /// <param name="destinationFile">Full path for the output merged PDF file.</param>
        /// <returns>True if merge was successful and output created, false otherwise.</returns>
        public static bool MergeFiles(IEnumerable<string> sourceFiles, string destinationFile)
        {
            try
            {
                using (PdfDocument outputDocument = new PdfDocument())
                {
                    int totalPagesAdded = 0;

                    foreach (string file in sourceFiles)
                    {
                        if (string.IsNullOrEmpty(file) || !File.Exists(file))
                            continue;

                        try
                        {
                            using (PdfDocument inputDocument = PdfReader.Open(file, PdfDocumentOpenMode.Import))
                            {
                                int count = inputDocument.PageCount;
                                for (int idx = 0; idx < count; idx++)
                                {
                                    PdfPage page = inputDocument.Pages[idx];
                                    outputDocument.AddPage(page);
                                    totalPagesAdded++;
                                }
                            }
                        }
                        catch (Exception innerEx)
                        {
                            Utilities.WriteLog("PdfMergeUtil single file read error (" + file + "): " + innerEx.Message);
                        }
                    }

                    if (totalPagesAdded > 0)
                    {
                        string dir = Path.GetDirectoryName(destinationFile);
                        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        {
                            Directory.CreateDirectory(dir);
                        }

                        outputDocument.Save(destinationFile);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Utilities.WriteLog("PdfMergeUtil error merging files to (" + destinationFile + "): " + ex.Message + "\r\n" + ex.StackTrace);
            }
            return false;
        }
    }
}
