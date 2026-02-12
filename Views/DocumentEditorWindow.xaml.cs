using System.IO;
using System.Windows;

private void Save_Click(object sender, RoutedEventArgs e)
{
    // ... (التحقق من المدخلات)

    // نسخ الملف لمجلد آمن داخل البرنامج
    string archiveFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ArchivedFiles");
    if (!Directory.Exists(archiveFolder)) Directory.CreateDirectory(archiveFolder);

    string extension = Path.GetExtension(selectedFilePath);
    string newFileName = $"{Guid.NewGuid()}{extension}"; // اسم فريد لمنع التكرار
    string destPath = Path.Combine(archiveFolder, newFileName);

    try
    {
        File.Copy(selectedFilePath, destPath);
        // الآن احفظ destPath في الداتابيس بدل المسار الأصلي
        // ... (كود الحفظ في الداتابيس)
    }
    catch (Exception ex)
    {
        MessageBox.Show("فشل نسخ الملف: " + ex.Message);
    }
}