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
        /// Normalizes ReportViewer-generated PDF byte streams in-memory before opening with PdfSharp.
        /// ReportViewer writes "stream \r\n" (with a trailing space after 'stream').
        /// PdfSharp 1.32 does not skip this space, causing it to read "\r\n" into the compressed Flate stream
        /// data, which breaks zlib decompression in PDF readers and turns merged pages completely blank/white.
        /// Replacing " stream \r\n" with "  stream\r\n" preserves the exact byte count (xref offsets remain
        /// 100% valid) while eliminating the space after 'stream' so PdfSharp reads clean streams.
        /// </summary>
        private static Stream OpenNormalizedPdfStream(string filePath)
        {
            byte[] bytes = File.ReadAllBytes(filePath);

            for (int i = 0; i <= bytes.Length - 10; i++)
            {
                // Match: 0x20 's' 't' 'r' 'e' 'a' 'm' 0x20 0x0D 0x0A (" stream \r\n")
                if (bytes[i] == 0x20 &&
                    bytes[i + 1] == 0x73 && bytes[i + 2] == 0x74 && bytes[i + 3] == 0x72 &&
                    bytes[i + 4] == 0x65 && bytes[i + 5] == 0x61 && bytes[i + 6] == 0x6D &&
                    bytes[i + 7] == 0x20 && bytes[i + 8] == 0x0D && bytes[i + 9] == 0x0A)
                {
                    bytes[i] = 0x20;     // space
                    bytes[i + 1] = 0x20; // space
                    bytes[i + 2] = 0x73; // s
                    bytes[i + 3] = 0x74; // t
                    bytes[i + 4] = 0x72; // r
                    bytes[i + 5] = 0x65; // e
                    bytes[i + 6] = 0x61; // a
                    bytes[i + 7] = 0x6D; // m
                    bytes[i + 8] = 0x0D; // \r
                    bytes[i + 9] = 0x0A; // \n
                }
                // Also match: 0x0A 's' 't' 'r' 'e' 'a' 'm' 0x20 0x0D 0x0A ("\nstream \r\n")
                else if (bytes[i] == 0x0A &&
                         bytes[i + 1] == 0x73 && bytes[i + 2] == 0x74 && bytes[i + 3] == 0x72 &&
                         bytes[i + 4] == 0x65 && bytes[i + 5] == 0x61 && bytes[i + 6] == 0x6D &&
                         bytes[i + 7] == 0x20 && bytes[i + 8] == 0x0D && bytes[i + 9] == 0x0A)
                {
                    bytes[i] = 0x0A;     // \n
                    bytes[i + 1] = 0x20; // space
                    bytes[i + 2] = 0x73; // s
                    bytes[i + 3] = 0x74; // t
                    bytes[i + 4] = 0x72; // r
                    bytes[i + 5] = 0x65; // e
                    bytes[i + 6] = 0x61; // a
                    bytes[i + 7] = 0x6D; // m
                    bytes[i + 8] = 0x0D; // \r
                    bytes[i + 9] = 0x0A; // \n
                }
            }

            return new MemoryStream(bytes);
        }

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
                            using (Stream normalizedStream = OpenNormalizedPdfStream(file))
                            using (PdfDocument inputDocument = PdfReader.Open(normalizedStream, PdfDocumentOpenMode.Import))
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
