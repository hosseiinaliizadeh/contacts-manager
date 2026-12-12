# Contacts Manager

<div dir="rtl" align="right">

**مدیریت مخاطبین**

</div>

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

<a name="english"></a>

## English

[فارسی](#persian) · [Screenshots & Demo](#media)

A Persian WinForms contact manager with login, phone validation and contact removal.

### Overview

A small Persian-language contact manager built with Windows Forms.

### Features

- Demo login
- first and last name and phone number entry
- paired contact and phone lists
- removal of selected contact
- basic phone validation (starts with 0 and length 11).

### Requirements

- Windows 10 or 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack (Developer Pack)

### Getting started

1. Clone or download this repository and extract it if needed.
2. Open `ContactsManager.sln` in Visual Studio.
3. Build the solution (`Ctrl+Shift+B`), then press `F5` to run.

### How to use

Sign in, enter a first name, last name and phone number, then click Add. Select an entry and click Remove to delete it.

### Demo login

| Username | Password |
| --- | --- |
| `hossein` | `1382` |

These are hard-coded educational demo credentials from the original project, not suitable for real authentication. Do not reuse them for any real account.

### Notes and limitations

Contacts are stored in the form lists during the session; no database or persistent storage. The phone check is length and prefix only.

### Technology

C#, Windows Forms, .NET Framework 4.7.2, Visual Studio.

### Project structure

- `ContactsManager.sln` — Visual Studio solution
- `ContactsManager/` — application source, forms, configuration and any required resources
- `.gitignore` — excludes generated build and IDE files

### License and assets

No license has been assigned in this package. The original source and any included graphics are retained. Before public redistribution, confirm rights to any third-party images and choose a license for code you own.

[Back to English](#english) · [نسخه فارسی](#persian) · [Screenshots & Demo](#media)

---

<a name="persian"></a>

## فارسی

[English](#english) · [تصاویر و نمونه اجرا](#media)

<div dir="rtl" align="right">

برنامه مدیریت مخاطبین فارسی با صفحه ورود، اعتبارسنجی شماره تلفن و امکان حذف مخاطب.

### معرفی پروژه

یک برنامه دسکتاپ کوچک برای مدیریت مخاطبین با رابط فارسی، ساخته‌شده با Windows Forms.

### امکانات

- ورود با حساب آزمایشی
- ثبت نام، نام خانوادگی و شماره تلفن
- نمایش فهرست مرتبط نام مخاطبین و شماره‌های تلفن
- حذف مخاطب انتخاب‌شده
- اعتبارسنجی اولیه شماره تلفن (شروع با صفر و طول ۱۱ رقم)

### پیش‌نیازها

- ویندوز ۱۰ یا ۱۱
- Visual Studio 2022 به همراه مؤلفه **.NET desktop development**
- بسته توسعه و هدف‌گیری .NET Framework 4.7.2 (Developer Pack)

### راه‌اندازی

1. مخزن را Clone کنید یا فایل ZIP آن را دانلود و استخراج کنید.
2. فایل `ContactsManager.sln` را در Visual Studio باز کنید.
3. با `Ctrl+Shift+B` پروژه را Build کنید و سپس برای اجرا `F5` را بزنید.

### نحوه استفاده

ابتدا وارد برنامه شوید. نام، نام خانوادگی و شماره تلفن را وارد کنید و دکمه افزودن را بزنید. برای حذف، مخاطب موردنظر را انتخاب کرده و دکمه حذف را فشار دهید.

### اطلاعات ورود آزمایشی

| نام کاربری | رمز عبور |
| --- | --- |
| `hossein` | `1382` |

این اطلاعات ورود آزمایشی در کد اصلی به‌صورت ثابت قرار دارند و صرفاً برای اهداف آموزشی هستند؛ برای احراز هویت واقعی مناسب نیستند. از آن‌ها برای حساب‌های واقعی استفاده نکنید.

### نکات و محدودیت‌ها

مخاطبین فقط در طول اجرای برنامه در فهرست‌های فرم نگهداری می‌شوند؛ بانک اطلاعاتی یا ذخیره دائمی وجود ندارد. اعتبارسنجی تلفن صرفاً طول و پیش‌شماره را بررسی می‌کند.

### فناوری‌های استفاده‌شده

C#، Windows Forms، .NET Framework 4.7.2 و Visual Studio.

### ساختار پروژه

- `ContactsManager.sln` — فایل Solution ویژوال استودیو
- `ContactsManager/` — کدهای برنامه، فرم‌ها، تنظیمات و منابع موردنیاز
- `.gitignore` — جلوگیری از ورود فایل‌های تولیدشده هنگام Build و فایل‌های محیط توسعه به مخزن

### مجوز و منابع گرافیکی

در این بسته مجوزی تعیین نشده است. کد اصلی و منابع گرافیکی همراه آن حفظ شده‌اند. پیش از بازنشر عمومی، حقوق استفاده از تصاویر متعلق به اشخاص ثالث را بررسی کنید و برای کد متعلق به خودتان مجوز مناسب انتخاب کنید.

</div>

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

---

<a name="media"></a>

## Screenshots & Demo / تصاویر و نمونه اجرا

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)

> Screenshots and demo will be added here. / تصاویر و نمونه اجرا به‌زودی در این بخش قرار می‌گیرند.

<!--
MAINTAINER / راهنمای صاحب پروژه:
Create docs/media/ at the repository root (next to README.md).
Upload the files listed below with the exact names. Uncomment each corresponding block when its file exists.
پوشه docs/media را کنار README.md بسازید؛ فایل‌ها را با همین نام‌ها آپلود کنید و پس از آپلود، علامت‌های کامنت هر بخش را بردارید.
Delete the visible "Screenshots and demo will be added here" notice when media is available.
پس از افزودن تصاویر، پیام «به‌زودی» را حذف کنید.
Use synthetic sample data; do not show personal information. / از اطلاعات ساختگی استفاده کنید.
-->

<!--
### Login screen / صفحه ورود

![Login screen / صفحه ورود](docs/media/login.png)
-->

<!--
### Contact list with sample entries / فهرست مخاطبین با اطلاعات ساختگی

![Contact list with sample entries / فهرست مخاطبین با اطلاعات ساختگی](docs/media/contacts.png)
-->

<!--
### Adding and removing a contact / افزودن و حذف مخاطب

![Adding and removing a contact / افزودن و حذف مخاطب](docs/media/demo.gif)
-->

[English](#english) · [فارسی](#persian) · [Screenshots & Demo / تصاویر و نمونه اجرا](#media)
