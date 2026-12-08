using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Cleaner
{
    public partial class MainController
    {
        private void AddSelectedAppsToWhitelist()
        {
            List<AppRow> sel = GridApps.SelectedItems.OfType<AppRow>().Where(x => x.Kind == "Kill").ToList();
            if (sel.Count > 0) AddRowsToWhitelistInternal(sel);
        }

        private void AddRowsToWhitelistInternal(List<AppRow> rows)
        {
            int added = 0;
            foreach (AppRow r in rows)
            {
                string pat = r.Name + "*";
                RuleEntry existing = _whiteRules.FirstOrDefault(x => x.Rule.Equals(pat, StringComparison.OrdinalIgnoreCase) || x.Rule.Equals(r.Name, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    if (!existing.Enabled) { existing.Enabled = true; added++; }
                }
                else
                {
                    _whiteRules.Add(new RuleEntry { Rule = pat, Note = Loc.T("NoteFromRunning"), Enabled = true, Icon = r.Icon });
                    added++;
                }
            }
            if (added > 0)
            {
                WhitelistService.Save(_whiteRules);
                SyncCollectionsFromLists();
                ShowToast(Loc.F("ToastAddedWhiteFmt", added), "Success");
                RefreshAsync(false);
            }
        }

        private void RemoveSelectedAppsFromWhitelist()
        {
            List<AppRow> sel = GridApps.SelectedItems.OfType<AppRow>().Where(x => x.Kind == "White").ToList();
            if (sel.Count > 0) RemoveRowsFromWhitelistInternal(sel);
        }

        private void RemoveRowsFromWhitelistInternal(List<AppRow> rows)
        {
            RuleMatcher matcher = new RuleMatcher(_whiteRules);
            HashSet<RuleEntry> toRemove = new HashSet<RuleEntry>();
            foreach (AppRow r in rows)
            {
                foreach (RuleEntry mr in matcher.GetMatchingRules(r.Name)) toRemove.Add(mr);
            }
            if (toRemove.Count == 0) return;

            foreach (RuleEntry r in toRemove) _whiteRules.Remove(r);
            WhitelistService.Save(_whiteRules);
            SyncCollectionsFromLists();
            ShowToast(Loc.F("ToastRemovedWhiteFmt", toRemove.Count), "Info");
            RefreshAsync(false);
        }

        private void AddRowsToDeepKeep(List<AppRow> rows)
        {
            int added = 0;
            foreach (AppRow r in rows)
            {
                string pat = r.Name + "*";
                RuleEntry ex = _deepKeepRules.FirstOrDefault(x => x.Rule.Equals(pat, StringComparison.OrdinalIgnoreCase) || x.Rule.Equals(r.Name, StringComparison.OrdinalIgnoreCase));
                if (ex != null) { if (!ex.Enabled) { ex.Enabled = true; added++; } }
                else { _deepKeepRules.Add(new RuleEntry { Rule = pat, Note = Loc.T("NoteFromDeepKeep"), Enabled = true, Icon = r.Icon }); added++; }
            }
            if (added > 0)
            {
                WhitelistService.SaveDeepKeep(_deepKeepRules);
                SyncCollectionsFromLists();
                UpdateAllRuleMatches();
                ShowToast(Loc.F("ToastAddedDeepFmt", added), "Success");
            }
        }

        private void AddRowsToSysProtect(List<AppRow> rows)
        {
            int added = 0;
            foreach (AppRow r in rows)
            {
                if (WhitelistService.IsKernelLocked(r.Name)) continue;
                RuleEntry ex = _sysProtectRules.FirstOrDefault(x => x.Rule.Equals(r.Name, StringComparison.OrdinalIgnoreCase));
                if (ex != null) { if (!ex.Enabled) { ex.Enabled = true; added++; } }
                else { _sysProtectRules.Add(new RuleEntry { Rule = r.Name, Note = Loc.T("NoteFromSysProtect"), Enabled = true, IsLocked = false, Category = Loc.T("CatCustomSys"), Icon = r.Icon }); added++; }
            }
            if (added > 0)
            {
                WhitelistService.SaveSystemProtected(_sysProtectRules);
                SyncCollectionsFromLists();
                ShowToast(Loc.F("ToastAddedSysFmt", added), "Success");
                RefreshAsync(false);
            }
        }

        private void RemoveRowsFromSysProtect(List<AppRow> rows)
        {
            int removed = 0;
            bool hitLocked = false;
            RuleMatcher matcher = new RuleMatcher(_sysProtectRules);
            foreach (AppRow r in rows)
            {
                if (WhitelistService.IsKernelLocked(r.Name)) { hitLocked = true; continue; }
                List<RuleEntry> hits = matcher.GetMatchingRules(r.Name).Where(x => !x.IsLocked).ToList();
                foreach (RuleEntry h in hits) { h.Enabled = false; removed++; }
            }
            if (removed > 0)
            {
                WhitelistService.SaveSystemProtected(_sysProtectRules);
                SyncCollectionsFromLists();
                ShowToast(Loc.F("ToastDisabledSysFmt", removed), "Info");
                RefreshAsync(false);
            }
            else if (hitLocked)
            {
                ShowToast(Loc.T("ToastKernelCannotDisable"), "Warn");
            }
        }

        // ==================== 通用规则增删改查 ====================
        private void AddRuleGeneric(TextBox txtRule, TextBox txtNote, List<RuleEntry> list, ObservableCollection<RuleEntry> col, Action<IEnumerable<RuleEntry>> saveFn, string fallbackNote, bool triggersScanRefresh)
        {
            string raw = (txtRule.Text ?? "").Trim();
            if (string.IsNullOrEmpty(raw)) return;
            if (raw.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) raw = raw.Substring(0, raw.Length - 4).Trim();
            if (string.IsNullOrEmpty(raw)) return;

            if (list.Any(x => x.Rule.Equals(raw, StringComparison.OrdinalIgnoreCase)))
            {
                ShowToast(Loc.F("ToastRuleExistsFmt", raw), "Warn");
                return;
            }

            string note = (txtNote.Text ?? "").Trim();
            RuleEntry entry = new RuleEntry
            {
                Rule = raw,
                Note = string.IsNullOrEmpty(note) ? fallbackNote : note,
                Enabled = true,
                IsLocked = false,
                Icon = Scanner.ResolveRuleIcon(raw)
            };
            list.Add(entry);
            col.Add(entry);
            saveFn(list);

            txtRule.Text = "";
            txtNote.Text = "";
            UpdateSidebarBadges();
            UpdateAllRuleMatches();
            ShowToast(Loc.F("ToastRuleAddedFmt", raw), "Success");
            if (triggersScanRefresh) RefreshAsync(false);
        }

        private void PickExeToRuleList(List<RuleEntry> list, ObservableCollection<RuleEntry> col, Action<IEnumerable<RuleEntry>> saveFn, string listName, bool triggersScanRefresh)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Title = Loc.F("OfdAddRuleTitleFmt", listName),
                Filter = Loc.T("OfdExeFilter"),
                Multiselect = true
            };
            if (ofd.ShowDialog(Win) != true) return;

            int added = 0;
            foreach (string fp in ofd.FileNames)
            {
                string name = System.IO.Path.GetFileNameWithoutExtension(fp);
                if (string.IsNullOrWhiteSpace(name)) continue;
                string pat = name + "*";
                if (list.Any(x => x.Rule.Equals(pat, StringComparison.OrdinalIgnoreCase) || x.Rule.Equals(name, StringComparison.OrdinalIgnoreCase))) continue;

                RuleEntry entry = new RuleEntry
                {
                    Rule = pat,
                    Note = Loc.F("NoteImportedFileFmt", System.IO.Path.GetFileName(fp)),
                    Enabled = true,
                    IsLocked = false,
                    Icon = Scanner.GetIcon(fp)
                };
                list.Add(entry);
                col.Add(entry);
                added++;
            }
            if (added > 0)
            {
                saveFn(list);
                UpdateSidebarBadges();
                UpdateAllRuleMatches();
                ShowToast(Loc.F("ToastImportedFmt", added, listName), "Success");
                if (triggersScanRefresh) RefreshAsync(false);
            }
        }

        private void EditRuleEntry(RuleEntry entry, string modalTitle, List<RuleEntry> list, Action<IEnumerable<RuleEntry>> saveFn, bool triggersScanRefresh)
        {
            string r = entry.Rule;
            string n = entry.Note;
            if (!RuleEditModal.ShowEditRule(Win, modalTitle, Loc.T("EditRuleSubSync"), ref r, ref n)) return;
            if (r.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) r = r.Substring(0, r.Length - 4).Trim();
            entry.Rule = r;
            entry.Note = n;
            entry.Icon = Scanner.ResolveRuleIcon(r);
            saveFn(list);
            UpdateAllRuleMatches();
            ShowToast(Loc.F("ToastRuleSavedFmt", r), "Success");
            if (triggersScanRefresh) RefreshAsync(false);
        }

        private void OnWhiteToggleClick(object sender, RoutedEventArgs e)
        {
            CheckBox cb = e.OriginalSource as CheckBox;
            if (cb == null || cb.Uid != "WhiteToggleChk") return;
            WhitelistService.Save(_whiteRules);
            UpdateSidebarBadges();
            RefreshAsync(false);
        }

        private void OnGridWhiteClick(object sender, RoutedEventArgs e)
        {
            Button btn = e.OriginalSource as Button;
            if (btn == null) return;
            RuleEntry r = btn.Tag as RuleEntry;
            if (r == null) return;

            if (btn.Uid == "RuleEditBtn")
            {
                EditRuleEntry(r, Loc.T("EditWhiteRuleTitle"), _whiteRules, WhitelistService.Save, true);
                e.Handled = true;
            }
            else if (btn.Uid == "RuleDelBtn")
            {
                _whiteRules.Remove(r);
                _whiteCollection.Remove(r);
                WhitelistService.Save(_whiteRules);
                UpdateSidebarBadges();
                ShowToast(Loc.F("ToastWhiteDeletedFmt", r.Rule), "Info");
                RefreshAsync(false);
                e.Handled = true;
            }
        }

        private void DeleteSelectedWhiteRules()
        {
            List<RuleEntry> targets = GridRules.SelectedItems.OfType<RuleEntry>().ToList();
            if (targets.Count == 0) return;
            foreach (RuleEntry t in targets) { _whiteRules.Remove(t); _whiteCollection.Remove(t); }
            WhitelistService.Save(_whiteRules);
            UpdateSidebarBadges();
            ShowToast(Loc.F("ToastWhiteDeletedCountFmt", targets.Count), "Info");
            RefreshAsync(false);
        }

        private void ResetWhitelistRules()
        {
            int ans = ConfirmModal.Show(Win, "Danger", Loc.T("ConfirmResetWhiteTitle"), Loc.T("ConfirmResetWhiteMsg"), null, new[] { Loc.T("BtnConfirmReset"), Loc.T("Cancel") }, 1);
            if (ans != 0) return;
            _whiteRules = WhitelistService.ParseText(WhitelistService.DefaultTemplate);
            WhitelistService.Save(_whiteRules);
            SyncCollectionsFromLists();
            ShowToast(Loc.T("ToastResetWhiteDone"), "Success");
            RefreshAsync(false);
        }

        private void OnDeepToggleClick(object sender, RoutedEventArgs e)
        {
            CheckBox cb = e.OriginalSource as CheckBox;
            if (cb == null || cb.Uid != "DeepToggleChk") return;
            WhitelistService.SaveDeepKeep(_deepKeepRules);
            UpdateAllRuleMatches();
        }

        private void OnGridDeepKeepClick(object sender, RoutedEventArgs e)
        {
            Button btn = e.OriginalSource as Button;
            if (btn == null) return;
            RuleEntry r = btn.Tag as RuleEntry;
            if (r == null) return;

            if (btn.Uid == "DeepEditBtn")
            {
                EditRuleEntry(r, Loc.T("EditDeepRuleTitle"), _deepKeepRules, WhitelistService.SaveDeepKeep, false);
                e.Handled = true;
            }
            else if (btn.Uid == "DeepDelBtn")
            {
                _deepKeepRules.Remove(r);
                _deepKeepCollection.Remove(r);
                WhitelistService.SaveDeepKeep(_deepKeepRules);
                ShowToast(Loc.F("ToastDeepDeletedFmt", r.Rule), "Info");
                e.Handled = true;
            }
        }

        private void ResetDeepKeepRules()
        {
            int ans = ConfirmModal.Show(Win, "Danger", Loc.T("ConfirmResetDeepTitle"), Loc.T("ConfirmResetDeepMsg"), null, new[] { Loc.T("BtnConfirmReset"), Loc.T("Cancel") }, 1);
            if (ans != 0) return;
            Dictionary<string, string> notes = RuleFileHelper.ExtractNotesFromTemplate(WhitelistService.DefaultDeepKeepTemplate);
            _deepKeepRules = RuleFileHelper.ParseRuleText(WhitelistService.DefaultDeepKeepTemplate, notes, Loc.T("FallbackDeepNote"));
            WhitelistService.SaveDeepKeep(_deepKeepRules);
            SyncCollectionsFromLists();
            UpdateAllRuleMatches();
            ShowToast(Loc.T("ToastResetDeepDone"), "Success");
        }

        private void OnSysToggleClick(object sender, RoutedEventArgs e)
        {
            CheckBox cb = e.OriginalSource as CheckBox;
            if (cb == null || cb.Uid != "SysToggleChk") return;
            WhitelistService.SaveSystemProtected(_sysProtectRules);
            UpdateSidebarBadges();
            RefreshAsync(false);
        }

        private void OnGridSysClick(object sender, RoutedEventArgs e)
        {
            Button btn = e.OriginalSource as Button;
            if (btn == null) return;
            RuleEntry r = btn.Tag as RuleEntry;
            if (r == null || r.IsLocked) return;

            if (btn.Uid == "SysEditBtn")
            {
                EditRuleEntry(r, Loc.T("EditSysRuleTitle"), _sysProtectRules, WhitelistService.SaveSystemProtected, true);
                e.Handled = true;
            }
            else if (btn.Uid == "SysDelBtn")
            {
                _sysProtectRules.Remove(r);
                _sysProtectCollection.Remove(r);
                WhitelistService.SaveSystemProtected(_sysProtectRules);
                UpdateSidebarBadges();
                ShowToast(Loc.F("ToastSysDeletedFmt", r.Rule), "Info");
                RefreshAsync(false);
                e.Handled = true;
            }
        }

        private void DeleteSelectedSysRules()
        {
            List<RuleEntry> targets = GridSysProtect.SelectedItems.OfType<RuleEntry>().Where(x => !x.IsLocked).ToList();
            if (targets.Count == 0) return;
            foreach (RuleEntry t in targets) { _sysProtectRules.Remove(t); _sysProtectCollection.Remove(t); }
            WhitelistService.SaveSystemProtected(_sysProtectRules);
            UpdateSidebarBadges();
            ShowToast(Loc.F("ToastSysDeletedCountFmt", targets.Count), "Info");
            RefreshAsync(false);
        }

        private void ResetSysProtectRules()
        {
            int ans = ConfirmModal.Show(Win, "Danger", Loc.T("ConfirmResetSysTitle"), Loc.T("ConfirmResetSysMsg"), null, new[] { Loc.T("BtnConfirmReset"), Loc.T("Cancel") }, 1);
            if (ans != 0) return;
            try { File.WriteAllText(WhitelistService.GetSystemProtectFilePath(), WhitelistService.DefaultSystemProtectTemplate, Encoding.UTF8); } catch { }
            _sysProtectRules = WhitelistService.LoadSystemProtected(true);
            SyncCollectionsFromLists();
            ShowToast(Loc.T("ToastResetSysDone"), "Success");
            RefreshAsync(false);
        }

        // ==================== 常驻恢复清单管理 ====================
        private void OnResidentToggleClick(object sender, RoutedEventArgs e)
        {
            CheckBox cb = e.OriginalSource as CheckBox;
            if (cb == null || cb.Uid != "ResToggleChk") return;
            ResidentRestoreService.Save(_residentApps);
        }

        private void OnGridResidentClick(object sender, RoutedEventArgs e)
        {
            Button btn = e.OriginalSource as Button;
            if (btn == null) return;
            ResidentAppEntry item = btn.Tag as ResidentAppEntry;
            if (item == null) return;

            if (btn.Uid == "ResUpBtn")
            {
                MoveResidentItem(item, -1);
                e.Handled = true;
            }
            else if (btn.Uid == "ResDownBtn")
            {
                MoveResidentItem(item, 1);
                e.Handled = true;
            }
            else if (btn.Uid == "ResEditBtn")
            {
                if (RuleEditModal.ShowEditResident(Win, item))
                {
                    item.Icon = Scanner.GetIcon(item.Path) ?? Scanner.ResolveRuleIcon(item.Proc);
                    ResidentRestoreService.Save(_residentApps);
                    ShowToast(Loc.F("ToastResidentUpdatedFmt", item.Name), "Success");
                }
                e.Handled = true;
            }
            else if (btn.Uid == "ResDelBtn")
            {
                _residentApps.Remove(item);
                _residentCollection.Remove(item);
                ResidentRestoreService.Save(_residentApps);
                ShowToast(Loc.F("ToastResidentRemovedFmt", item.Name), "Info");
                e.Handled = true;
            }
        }

        private void MoveResidentItem(ResidentAppEntry item, int delta)
        {
            int idx = _residentApps.IndexOf(item);
            int next = idx + delta;
            if (idx < 0 || next < 0 || next >= _residentApps.Count) return;
            _residentApps.RemoveAt(idx);
            _residentApps.Insert(next, item);
            _residentCollection.Move(idx, next);
            ResidentRestoreService.Save(_residentApps);
            GridResident.SelectedItem = item;
        }

        private void AddResidentFromFile()
        {
            OpenFileDialog ofd = new OpenFileDialog { Title = Loc.T("OfdAddResidentTitle"), Filter = Loc.T("OfdExeOnlyFilter") };
            if (ofd.ShowDialog(Win) != true) return;
            string fp = ofd.FileName;
            string name = System.IO.Path.GetFileNameWithoutExtension(fp);
            ResidentAppEntry item = new ResidentAppEntry
            {
                Name = name,
                Proc = name,
                Path = fp,
                Args = "",
                IsUwp = false,
                Enabled = true,
                Icon = Scanner.GetIcon(fp)
            };
            if (RuleEditModal.ShowEditResident(Win, item))
            {
                _residentApps.Add(item);
                _residentCollection.Add(item);
                ResidentRestoreService.Save(_residentApps);
                ShowToast(Loc.F("ToastResidentAddedFmt", item.Name), "Success");
            }
        }

        private void ResetResidentList()
        {
            int ans = ConfirmModal.Show(Win, "Danger", Loc.T("ConfirmResetResidentTitle"), Loc.T("ConfirmResetResidentMsg"), null, new[] { Loc.T("BtnConfirmReset"), Loc.T("Cancel") }, 1);
            if (ans != 0) return;
            _residentApps = ResidentRestoreService.GetDefaults();
            ResidentRestoreService.Save(_residentApps);
            SyncCollectionsFromLists();
            ShowToast(Loc.T("ToastResetResidentDone"), "Success");
        }
    }
}
