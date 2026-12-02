# Dört İşlem Hesap Makinesi (C# Windows Forms)

Girilen iki sayının toplama, çıkarma, çarpma ve bölme işlemlerini yapan basit bir Windows Forms uygulaması.

## Özellikler
- İki sayı girişi (TextBox)
- `+`, `-`, `x`, `÷` butonları
- Sonucun Label üzerinde gösterilmesi
- Hatalı (sayı olmayan) girişte uyarı
- Sıfıra bölme kontrolü

## Gereksinimler
- Windows
- Visual Studio 2022 (".NET masaüstü geliştirme" iş yüküyle) veya .NET 8 SDK

## Çalıştırma
**Visual Studio ile:** `DortIslem/DortIslem.csproj` dosyasını açıp F5'e basın.

**Komut satırı ile:**
```
cd DortIslem
dotnet run
```

## Dosyalar
| Dosya | Açıklama |
| --- | --- |
| `Program.cs` | Uygulamanın başlangıç noktası |
| `Form1.cs` | Buton olayları ve hesaplama kodları |
| `Form1.Designer.cs` | Form üzerindeki nesnelerin tasarımı |
