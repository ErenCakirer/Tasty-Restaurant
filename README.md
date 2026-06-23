# Tasty-Restaurant (Kurumsal Backend Otomasyonu) 🍽️

Bu proje, kapsamlı bir .NET Backend Eğitim Kampı sürecinde, kurumsal mimari standartlarını ve en iyi pratikleri (Best Practices) öğrenmek amacıyla geliştirilmiştir. Eğitim sonrasında projenin backend mimari yapısı incelenerek özelleştirilmiş ve kişisel geliştirmelerle desteklenmiştir.

## 🚀 Öne Çıkan Teknik Özellikler
- **N-Tier Architecture (Katmanlı Mimari):** DataAccess, Business, Entity ve WebUI katmanları ayrıştırılarak Business Logic ile veri erişim süreçleri tamamen birbirinden koparılmıştır (Loose Coupling).
- **Repository Pattern:** Veri tabanı CRUD işlemleri generic bir yapıya taşınarak kod tekrarı önlenmiş ve sürdürülebilirlik sağlanmıştır.
- **RESTful API & Consume Mantığı:** UI katmanı (MVC), verileri doğrudan veri tabanından çekmek yerine hazırlanan API uçlarını (Endpoints) tüketecek şekilde kurgulanmıştır.
- **DTO (Data Transfer Object) Kullanımı:** Katmanlar arası veri taşınırken güvenlik ve performans amacıyla DTO yapıları entegre edilmiştir.

## 🛠️ Kullanılan Teknolojiler
- C# / .NET (ASP.NET Core Web API & MVC)
- Entity Framework Core
- MS SQL Server
