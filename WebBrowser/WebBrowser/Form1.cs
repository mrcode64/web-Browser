using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WebBrowser
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private  async void button1_Click(object sender, EventArgs e)
        {
            // التأكد أن هناك تبويب مفتوح أصلاً
            if (tabControl1.SelectedTab != null)
            {
                var currentWebView = tabControl1.SelectedTab.Controls[0] as Microsoft.Web.WebView2.WinForms.WebView2;

                if (currentWebView != null)
                {
                    // 2. هذا السطر الجديد (تهيئة المحرك)
                    await currentWebView.EnsureCoreWebView2Async(null);

                    string url = textBox.Text;

                    // حركة ذكية للبحث إذا لم يكن الرابط يبدأ بـ http
                    if (!url.StartsWith("http"))
                    {
                        url = "https://www.google.com/search?q=" + url;
                    }

                    currentWebView.CoreWebView2.Navigate(url);
                }
            }


        }

        private void textBox_Click(object sender, EventArgs e)
        {
          if(textBox.Text== "Type Here")
            {
                textBox.Text = "";
                textBox.ForeColor = Color.Black;
            }
        }

        private void btn_tab_Click(object sender, EventArgs e)
        {
            // 1. إنشاء صفحة جديدة في التبويبات
            TabPage newPage = new TabPage("Create New Page");

            // 2. إنشاء محرك المتصفح (WebView2) برمجياً
            var webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            webView.Dock = DockStyle.Fill; // خليه يملأ الصفحة كاملة

            // 3. أضف المتصفح داخل الصفحة الجديدة
            newPage.Controls.Add(webView);

            // 4. أضف الصفحة للـ TabControl
            tabControl1.TabPages.Add(newPage);

            // 5. انتقل للتبويب الجديد فوراً
            tabControl1.SelectedTab = newPage;

            // 6. تشغيل المحرك وفتح جوجل كبداية
           

        }
    }
}
