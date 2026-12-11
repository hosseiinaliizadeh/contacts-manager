# Contacts Manager

A Persian WinForms contact manager with login, phone validation and contact removal.

## Overview

A small Persian-language contact manager built with Windows Forms.

## Features

- Demo login
- first and last name and phone number entry
- paired contact and phone lists
- removal of selected contact
- basic phone validation (starts with 0 and length 11).

## Requirements

- Windows 10 or 11
- Visual Studio 2022 with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack (Developer Pack)

## Getting started

1. Clone or download this repository and extract it if needed.
2. Open `ContactsManager.sln` in Visual Studio.
3. Build the solution (`Ctrl+Shift+B`), then press `F5` to run.

## How to use

Sign in, enter a first name, last name and phone number, then click Add. Select an entry and click Remove to delete it.

## Demo login

| Username | Password |
| --- | --- |
| `hossein` | `1382` |

These are hard-coded educational demo credentials from the original project, not suitable for real authentication. Do not reuse them for any real account.

## Notes and limitations

Contacts are stored in the form lists during the session; no database or persistent storage. The phone check is length and prefix only.

## Technology

C#, Windows Forms, .NET Framework 4.7.2, Visual Studio.

## Project structure

- `ContactsManager.sln` — Visual Studio solution
- `ContactsManager/` — application source, forms, configuration and any required resources
- `.gitignore` — excludes generated build and IDE files

## License and assets

No license has been assigned in this package. The original source and any included graphics are retained. Before public redistribution, confirm rights to any third-party images and choose a license for code you own.
