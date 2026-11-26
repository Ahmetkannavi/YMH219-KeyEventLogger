# Tuş İzi · Key Event Logger

Klavye olaylarını Windows Forms üzerinde gözlemlemek için bir masaüstü aracı. Etkin pencerede bir tuşa basıp bıraktığınızda olay günlüğünde iki satır, fiziksel basış sayacında bir artış görürsünüz.

**Ahmed Kannavi** · Öğrenci no. **240541603** · YMH219 Nesne Tabanlı Programlama

## Kullanılan teknolojiler

C#, .NET 10, Windows Forms, KeyDown/KeyUp ve System.IO. Harici NuGet paketi gerektirmez.

## Kurulum ve çalıştırma

Windows 10/11 x64 üzerinde Git ve [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) kurulu olmalıdır. PowerShell'de aşağıdaki komutları sırayla çalıştırın.

```powershell
git clone https://github.com/Ahmetkannavi/YMH219-KeyEventLogger.git
cd YMH219-KeyEventLogger
dotnet restore .\KeyEventLogger.csproj
dotnet run --project .\KeyEventLogger.csproj -c Release
```

Visual Studio'da **.NET masaüstü geliştirme** iş yükü ve .NET 10 desteğiyle `KeyEventLogger.csproj` dosyasını açıp **F5** tuşuna basabilirsiniz.

## Kullanım

1. **Başlat** düğmesine basıp form açık ve odaktayken A tuşunu basılı tutun, ardından bırakın.
2. Günlükte zaman damgalı *Basıldı* ve *Bırakıldı* satırlarını inceleyin. Windows'un tuş tekrarları fiziksel basış sayısını artırmaz.
3. **Durdur** yeni olay alımını kapatır. **TXT kaydet…** görünen olayları seçtiğiniz yere UTF-8 metin olarak yazar. **Temizle** listeyi ve sayaçları sıfırlar.

## Kod ve doğrulama

`EventJournal`, o anda basılı tuşları bir `HashSet<Keys>` içinde tutar. `MainForm` etkin formdaki tuş olaylarını iletir. Odak kaybında basılı tuş kümesi temizlenir. Dosya yalnızca kullanıcı kaydetmeyi seçtiğinde yazılır.

Masaüstü testinde aynı A tuşu için basma, otomatik tekrar ve bırakma gönderildi. Sonuç **1 basış / 2 olay** oldu. A, B ve C için **3 basış / 6 olay** doğrulandı. Başka pencereye ve durdurulan günlüğe gönderilen tuşlar sayacı değiştirmedi. Kaydetme iletişim kutusu üzerinden oluşturulan TXT dosyasının altı satırı yeniden okunarak kontrol edildi. Temizle ile sayaç sıfıra döndü.

**Sınırlama.** Olaylar bellekte tutulur. Form odağı dışındayken bırakılan tuş için bir bırakma satırı oluşturulmaz. Günlükte klavye tuş adları gösterilir.

## Ekran görüntüleri

![Üç fiziksel basış ve altı tuş olayı](docs/ekranlar/01-olaylar.png)

![Durdurulan oturumda tamamlanan TXT kaydı](docs/ekranlar/02-disari-aktarim.png)

