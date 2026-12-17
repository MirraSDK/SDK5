using MirraGames.SDK.Common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UIElements;
using Logger = MirraGames.SDK.Common.Logger;

namespace MirraGames.SDK.Editor
{
    internal partial class PackageManagerView : VisualElement
    {
        public class PackageCardInfo
        {
            public string RepositoryHandle;
            public PackageInfo Info;
            public PackageDependencies Dependencies;
            public Texture2D Icon;
            public string Readme;
        }

        private readonly PackageManagerInspector PackageManagerInspector;
        private readonly Dictionary<HorizontalCard, PackageCardInfo> PackageCards = new();

        public PackageManagerView(PackageManagerInspector packageManagerInspector)
        {
            PackageManagerInspector = packageManagerInspector;
            VisualTreeReference reference = VisualTreeReference.Load(nameof(PackageManagerView));
            VisualTreeAsset asset = reference.VisualTree;
            asset.CloneTree(this);
            style.flexGrow = 1;
            _ = InitializeView();
        }

        private async Task InitializeView()
        {
            await CreatePackageCard("MirraSDK/SDK5");
            await CreatePackageCard("MirraSDK/SDK5-AdMob-API");
            await CreatePackageCard("MirraSDK/SDK5-AppLovin-API");
            await CreatePackageCard("MirraSDK/SDK5-Appodeal-API");
            await CreatePackageCard("MirraSDK/SDK5-CAS-API");
            await CreatePackageCard("MirraSDK/SDK5-CrazyGames-API");
            await CreatePackageCard("MirraSDK/SDK5-LevelPlay-API");
            await CreatePackageCard("MirraSDK/SDK5-MirraGamesService-API");
            await CreatePackageCard("MirraSDK/SDK5-RuStore-API");
            await CreatePackageCard("MirraSDK/SDK5-YandexMobileAds-API");
            await CreatePackageCard("MirraSDK/SDK5-Playgama-API");
            await CreatePackageCard("MirraSDK/SDK5-XSolla-API");
            await CreatePackageCard("MirraSDK/SDK5-OneStore-API");
        }

        private async Task CreatePackageCard(string repositoryHandle)
        {
            PackageInfo packageInfo = await GetPackageInfo(repositoryHandle);
            if (packageInfo == null)
            {
                Logger.CreateWarning(this, nameof(CreatePackageCard), "Unable to access repository", Naming.Quote(repositoryHandle));
                return;
            }

            bool isPackageInstalled = IsPackageInstalled(packageInfo.name);
            string localPackageVersion = GetLocalPackageVersion(packageInfo.name);
            HorizontalCard card = new()
            {
                HeaderText = $"{packageInfo.displayName}",
                DescriptionText = packageInfo.name,
                LetterText = packageInfo.displayName[..1].ToUpper(),
                HintText = isPackageInstalled ? $"Available: {packageInfo.version}\nInstalled: {localPackageVersion}" : $"Available: {packageInfo.version}\nNot installed"
            };
            PackageCardInfo cardInfo = new()
            {
                RepositoryHandle = repositoryHandle,
                Info = packageInfo
            };
            PackageCards.Add(card, cardInfo);
            contentContainer.Add(card);

            Task<Texture2D> packageIcon = GetPackagePng(repositoryHandle);
            _ = packageIcon.ContinueWith(task =>
            {
                if (task.Result != null)
                {
                    cardInfo.Icon = task.Result;
                    card.SetIcon(task.Result);
                }
            }, TaskScheduler.FromCurrentSynchronizationContext());

            Task<string> packageReadme = GetPackageReadme(repositoryHandle);
            _ = packageReadme.ContinueWith(task =>
            {
                if (task.Result != null)
                {
                    cardInfo.Readme = task.Result;
                }
            }, TaskScheduler.FromCurrentSynchronizationContext());

            Task<PackageDependencies> packageDependencies = GetPackageDependencies(repositoryHandle);
            _ = packageDependencies.ContinueWith(task =>
            {
                if (task.Result != null)
                {
                    cardInfo.Dependencies = task.Result;
                }
            }, TaskScheduler.FromCurrentSynchronizationContext());

            card.RegisterCallback<ClickEvent>(callback =>
            {
                SelectCard(card);
            });
        }

        private void SelectCard(HorizontalCard card)
        {
            DeselectCards();
            card.Select();

            PackageCardInfo cardInfo = PackageCards[card];

            string description = cardInfo.Info.description;
            if (string.IsNullOrEmpty(description))
            {
                description = Naming.Dash;
            }
            string registryPackagesSummary = GetRegistryPackagesSummary(cardInfo.Dependencies);
            if (!string.IsNullOrEmpty(registryPackagesSummary))
            {
                description = $"{description}\n\n{registryPackagesSummary}";
            }
            PackageManagerInspector.DescriptionLabel.text = description;

            string readme = cardInfo.Readme;
            if (string.IsNullOrEmpty(readme))
            {
                readme = Naming.Dash;
            }
            PackageManagerInspector.ReadmeLabel.text = readme;

            Button installButton = new()
            {
                text = $"Install {cardInfo.Info.displayName}"
            };
            installButton.clicked += () =>
            {
                string packageGitUrl = GetPackageGitUrl(cardInfo.RepositoryHandle);
                UnityEditor.PackageManager.Client.Add(packageGitUrl);
                Logger.CreateWarning(this, "Wait a few seconds! Unity Package Manager should start installing", cardInfo.Info.displayName);
            };

            Button autoInstallButton = new()
            {
                text = $"Install automatically (beta)"
            };
            autoInstallButton.clicked += async () =>
            {
                try
                {
                    autoInstallButton.SetEnabled(false);
                    installButton.SetEnabled(false);

                    UnityPackageManager.LockReload();
                    try
                    {
                        await UnityPackageManager.InstallLegacyDependencies(cardInfo.Dependencies);

                        string packageGitUrl = GetPackageGitUrl(cardInfo.RepositoryHandle);
                        Logger.CreateText(this, nameof(SelectCard), "Installing API package", Naming.Quote(cardInfo.Info.displayName));
                        await UnityPackageManager.ImportFromGit(packageGitUrl, cardInfo.Info.name);

                        Logger.CreateText(this, nameof(SelectCard), "Automatic installation completed for", Naming.Quote(cardInfo.Info.displayName));
                    }
                    finally
                    {
                        UnityPackageManager.UnlockReload();
                    }
                }
                catch (Exception exception)
                {
                    Logger.CreateError(this, nameof(SelectCard), "Automatic installation failed", exception.Message);
                }
                finally
                {
                    autoInstallButton.SetEnabled(true);
                    installButton.SetEnabled(true);
                }
            };

            Button updateButton = new()
            {
                text = $"Update {cardInfo.Info.displayName} to {cardInfo.Info.version}"
            };
            updateButton.clicked += () =>
            {
                string packageGitUrl = GetPackageGitUrl(cardInfo.RepositoryHandle);
                UnityEditor.PackageManager.Client.Add(packageGitUrl);
            };

            Button removeButton = new()
            {
                text = $"Remove {cardInfo.Info.displayName}"
            };
            removeButton.clicked += () =>
            {
                UnityEditor.PackageManager.Client.Remove(cardInfo.Info.name);
            };

            PackageManagerInspector.ActionButtonsElement.Clear();
            if (cardInfo.Dependencies != null && cardInfo.Dependencies.HasRegistryPackages)
            {
                AddRegistryPackageButtons(cardInfo, removeButton);
            }
            else if (IsPackageInstalled(cardInfo.Info.name))
            {
                if (GetLocalPackageVersion(cardInfo.Info.name) != cardInfo.Info.version)
                {
                    PackageManagerInspector.ActionButtonsElement.Add(updateButton);
                }
                PackageManagerInspector.ActionButtonsElement.Add(removeButton);
            }
            else
            {
                if (cardInfo.Dependencies != null)
                {
                    PackageManagerInspector.ActionButtonsElement.Add(autoInstallButton);
                }
                PackageManagerInspector.ActionButtonsElement.Add(installButton);
            }

            if (cardInfo.Dependencies?.UnityPackages != null)
            {
                foreach (string unityPackageUrl in cardInfo.Dependencies.UnityPackages)
                {
                    string packageName = GetUnityPackageDisplayName(unityPackageUrl);
                    Button unityPackageButton = new()
                    {
                        text = $"Import {packageName}"
                    };
                    unityPackageButton.clicked += async () =>
                    {
                        unityPackageButton.SetEnabled(false);
                        try
                        {
                            await UnityPackageManager.ImportFromUnityPackage(unityPackageUrl);
                        }
                        catch (Exception exception)
                        {
                            Logger.CreateError(this, nameof(SelectCard), "Failed to import unity package", exception.Message);
                        }
                        finally
                        {
                            unityPackageButton.SetEnabled(true);
                        }
                    };
                    PackageManagerInspector.ActionButtonsElement.Add(unityPackageButton);
                }
            }
        }

        // A package with registry dependencies is installed and updated together with them in one action,
        // because its code only compiles against the listed versions.
        private void AddRegistryPackageButtons(PackageCardInfo cardInfo, Button removeButton)
        {
            VisualElement actionButtons = PackageManagerInspector.ActionButtonsElement;
            PackageDependencies dependencies = cardInfo.Dependencies;
            string displayName = cardInfo.Info.displayName;
            string packageGitUrl = GetPackageGitUrl(cardInfo.RepositoryHandle);

            if (!IsPackageInstalled(cardInfo.Info.name))
            {
                actionButtons.Add(CreateActionButton($"Install {displayName}",
                    () => UnityPackageManager.InstallWithDependencies(dependencies, packageGitUrl, cardInfo.Info.name, false)));
                return;
            }

            if (GetLocalPackageVersion(cardInfo.Info.name) != cardInfo.Info.version)
            {
                actionButtons.Add(CreateActionButton($"Update {displayName} to {cardInfo.Info.version}",
                    () => UnityPackageManager.InstallWithDependencies(dependencies, packageGitUrl, cardInfo.Info.name, true)));
            }
            else if (UnityPackageManager.NeedsRegistrySync(dependencies))
            {
                actionButtons.Add(CreateActionButton($"Install dependencies of {displayName}",
                    () => UnityPackageManager.SyncRegistryDependencies(dependencies)));
            }

            if (dependencies.OptionalRegistryPackages != null)
            {
                foreach (OptionalRegistryPackage optionalPackage in dependencies.OptionalRegistryPackages)
                {
                    string label = string.IsNullOrEmpty(optionalPackage.Label) ? optionalPackage.Name : optionalPackage.Label;
                    if (IsPackageInstalled(optionalPackage.Name))
                    {
                        actionButtons.Add(CreateActionButton($"Remove {label}",
                            () => UnityPackageManager.RemoveRegistryPackage(optionalPackage.Name)));
                    }
                    else
                    {
                        actionButtons.Add(CreateActionButton($"Install {label}",
                            () => UnityPackageManager.InstallRegistryPackage(dependencies, optionalPackage)));
                    }
                }
            }

            actionButtons.Add(removeButton);
        }

        // Every action button is disabled while one action runs, so two Package Manager operations never overlap.
        private Button CreateActionButton(string text, Func<Task> action)
        {
            Button button = new()
            {
                text = text
            };
            button.clicked += async () =>
            {
                PackageManagerInspector.ActionButtonsElement.SetEnabled(false);
                try
                {
                    await action();
                }
                catch (Exception exception)
                {
                    Logger.CreateError(this, nameof(CreateActionButton), Naming.Quote(text), exception.Message);
                }
                finally
                {
                    PackageManagerInspector.ActionButtonsElement.SetEnabled(true);
                }
            };
            return button;
        }

        private string GetRegistryPackagesSummary(PackageDependencies dependencies)
        {
            if (dependencies == null || !dependencies.HasRegistryPackages)
            {
                return null;
            }
            StringBuilder summary = new();
            summary.Append("Registry packages:");
            foreach (RegistryPackage package in dependencies.RegistryPackages)
            {
                AppendRegistryPackageLine(summary, package.Name, package.Version, "not installed");
            }
            if (dependencies.OptionalRegistryPackages != null)
            {
                foreach (OptionalRegistryPackage package in dependencies.OptionalRegistryPackages)
                {
                    AppendRegistryPackageLine(summary, package.Name, package.Version, "optional, not installed");
                }
            }
            return summary.ToString();
        }

        private void AppendRegistryPackageLine(StringBuilder summary, string packageName, string listedVersion, string missingText)
        {
            string installedVersion = GetLocalPackageVersion(packageName);
            string state = installedVersion == null ? missingText : $"installed {installedVersion}";
            summary.Append($"\n{packageName} {listedVersion} ({state})");
        }

        private void DeselectCards()
        {
            foreach (HorizontalCard card in PackageCards.Keys)
            {
                card.Deselect();
            }
        }

        private bool IsPackageInstalled(string packageName)
        {
            return GetInstalledPackageInfo(packageName) != null;
        }

        private string GetLocalPackageVersion(string packageName)
        {
            UnityEditor.PackageManager.PackageInfo packageInfo = GetInstalledPackageInfo(packageName);
            return packageInfo?.version;
        }

        private UnityEditor.PackageManager.PackageInfo GetInstalledPackageInfo(string packageName)
        {
#if UNITY_2022_2_OR_NEWER
            UnityEditor.PackageManager.PackageInfo[] packages = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();
            foreach (UnityEditor.PackageManager.PackageInfo package in packages)
            {
                if (package.name == packageName)
                {
                    return package;
                }
            }
            return null;
#else
            return UnityEditor.PackageManager.PackageInfo.FindForPackageName(packageName);
#endif
        }

        private string GetUnityPackageDisplayName(string url)
        {
            try
            {
                Uri uri = new(url);
                return Path.GetFileNameWithoutExtension(uri.LocalPath);
            }
            catch
            {
                return "UnityPackage";
            }
        }

        private string GetGitHubRepositoryUrl(string repositoryHandle)
        {
            return $"https://github.com/{repositoryHandle}";
        }

        private string GetPackageJsonUrl(string repositoryHandle)
        {
            return $"https://raw.githubusercontent.com/{repositoryHandle}/refs/heads/main/package.json";
        }

        private string GetPackagePngUrl(string repositoryHandle)
        {
            return $"https://raw.githubusercontent.com/{repositoryHandle}/refs/heads/main/package.png";
        }

        private string GetPackageReadmeUrl(string repositoryHandle)
        {
            return $"https://raw.githubusercontent.com/{repositoryHandle}/refs/heads/main/README.md";
        }

        private string GetPackageGitUrl(string repositoryHandle)
        {
            return $"https://github.com/{repositoryHandle}.git";
        }

        private string GetDependenciesJsonUrl(string repositoryHandle)
        {
            return $"https://raw.githubusercontent.com/{repositoryHandle}/refs/heads/main/dependencies.json";
        }

        private async Task<PackageDependencies> GetPackageDependencies(string repositoryHandle)
        {
            string dependenciesJsonUrl = GetDependenciesJsonUrl(repositoryHandle);
            byte[] data = await Get(dependenciesJsonUrl);
            if (data == null)
            {
                return null;
            }
            try
            {
                string jsonResponse = Encoding.UTF8.GetString(data);
                PackageDependencies dependencies = JsonUtility.FromJson<PackageDependencies>(jsonResponse);
                return dependencies;
            }
            catch (Exception exception)
            {
                Logger.CreateError(this, nameof(GetPackageDependencies), exception, Naming.Quote(Encoding.UTF8.GetString(data)));
                return null;
            }
        }

        private async Task<string> GetPackageReadme(string repositoryHandle)
        {
            string readmeUrl = GetPackageReadmeUrl(repositoryHandle);
            byte[] data = await Get(readmeUrl);
            if (data == null)
            {
                return null;
            }
            return Encoding.UTF8.GetString(data);
        }

        private async Task<Texture2D> GetPackagePng(string repositoryHandle)
        {
            string packagePngUrl = GetPackagePngUrl(repositoryHandle);
            byte[] data = await Get(packagePngUrl);
            if (data == null)
            {
                return null;
            }
            Texture2D texture = new(2, 2, TextureFormat.RGBA32, false);
            texture.LoadImage(data, true);
            return texture;
        }

        private async Task<PackageInfo> GetPackageInfo(string repositoryHandle)
        {
            string packageJsonUrl = GetPackageJsonUrl(repositoryHandle);
            byte[] data = await Get(packageJsonUrl);
            if(data == null)
            {
                return null;
            }
            try
            {
                string jsonResponse = Encoding.UTF8.GetString(data);
                PackageInfo packageInfo = JsonUtility.FromJson<PackageInfo>(jsonResponse);
                return packageInfo;
            }
            catch (Exception exception)
            {
                Logger.CreateError(this, nameof(GetPackageInfo), exception, Naming.Quote(Encoding.UTF8.GetString(data)));
                return null;
            }
        }

        private async Task<byte[]> Get(string url)
        {
            Logger.CreateText(this, nameof(Get), Naming.Quote(url));
            using UnityWebRequest webRequest = UnityWebRequest.Get(url);
            UnityWebRequestAsyncOperation asyncOperation = webRequest.SendWebRequest();
            DateTime timeoutDateTime = DateTime.UtcNow.AddSeconds(10);
            while (!asyncOperation.isDone && DateTime.UtcNow < timeoutDateTime)
            {
                await Task.Delay(100);
            }
            if (!asyncOperation.isDone)
            {
                Logger.CreateWarning(this, nameof(Get), "Request timed out", Naming.Quote(url));
                webRequest.Abort();
                return null;
            }
            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Logger.CreateWarning(this, nameof(Get), "Request failed", Naming.Quote(webRequest.error), Naming.Quote(url));
                return null;
            }
            return webRequest.downloadHandler.data;
        }

        private new VisualElement contentContainer
        {
            get => this.Q<VisualElement>(nameof(contentContainer));
        }
    }
}