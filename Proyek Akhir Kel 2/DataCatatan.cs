using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyek_Akhir_Kel_2
{
    
    
        public class ItemCatatan
        {
           // Properti untuk menyimpan teks judul catatan
            public string Judul { get; set; }
           // Properti untuk menyimpan teks isi catatan
            public string Isi { get; set; }
        }
            // Class penyimpanan global (static) agar data catatan bisa diakses bersama oleh form Fokus dan LihatCatatan
        public static class DataCatatan
        {
            // Daftar (List) untuk menampung banyak objek ItemCatatan selama aplikasi berjalan
            public static List<ItemCatatan> DaftarCatatan = new List<ItemCatatan>();


            // Variabel boolean untuk menandai apakah target catatan, fokus, dan today sudah selesai
            public static bool TargetCatatanSelesai = false;
            public static bool TargetFokusSelesai = false;
            public static bool TargetTodaySelesai = false;

             public static int HitungTargetSelesai()
             {
            // Menghitung jumlah target yang sudah selesai
                int total = 0;
                 if (TargetCatatanSelesai) total++;
                 if (TargetFokusSelesai) total++;
                 if (TargetTodaySelesai) total++;
                return total;
        }
             }
        
        
}
