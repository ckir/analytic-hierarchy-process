; SPDX-License-Identifier: PolyForm-Noncommercial-1.0.0
; Copyright (c) 2026 Costas Kirgoussios
; Inno Setup 7 Greek language file for AHP Workbench (UTF-8 with BOM, code page 1253).
; Note: Do not place any preprocessor directives or lines starting with '#' in .isl files.

[LangOptions]
LanguageName=Ελληνικά
LanguageID=$0408
LanguageCodePage=1253

[Messages]

; *** Application titles
SetupAppTitle=Εγκατάσταση
SetupWindowTitle=Εγκατάσταση - %1
UninstallAppTitle=Απεγκατάσταση
UninstallAppFullTitle=Απεγκατάσταση %1

; *** Misc. common
InformationTitle=Πληροφορίες
ConfirmTitle=Επιβεβαίωση
ErrorTitle=Σφάλμα

; *** SetupLdr messages
SetupLdrStartupMessage=Θα εγκατασταθεί το %1. Θέλετε να συνεχίσετε;
LdrCannotCreateTemp=Αδυναμία δημιουργίας προσωρινού αρχείου. Η εγκατάσταση ακυρώθηκε
LdrCannotExecTemp=Αδυναμία εκτέλεσης αρχείου στον προσωρινό φάκελο. Η εγκατάσταση ακυρώθηκε
HelpTextNote=

; *** Startup error messages
LastErrorMessage=%1.%n%nΣφάλμα %2: %3
SetupFileMissing=Λείπει το αρχείο %1 από τον φάκελο εγκατάστασης. Διορθώστε το πρόβλημα ή αποκτήστε νέο αντίγραφο του προγράμματος.
SetupFileCorrupt=Τα αρχεία εγκατάστασης είναι κατεστραμμένα. Αποκτήστε νέο αντίγραφο του προγράμματος.
SetupFileCorruptOrWrongVer=Τα αρχεία εγκατάστασης είναι κατεστραμμένα ή μη συμβατά με αυτήν την έκδοση του προγράμματος εγκατάστασης. Διορθώστε το πρόβλημα ή αποκτήστε νέο αντίγραφο του προγράμματος.
InvalidParameter=Δόθηκε μη έγκυρη παράμετρος στη γραμμή εντολών:%n%n%1
SetupAlreadyRunning=Η εγκατάσταση εκτελείται ήδη.
WindowsVersionNotSupported=Αυτό το πρόγραμμα δεν υποστηρίζει την έκδοση των Windows που εκτελείται στον υπολογιστή σας.
WindowsServicePackRequired=Αυτό το πρόγραμμα απαιτεί %1 Service Pack %2 ή νεότερη έκδοση.
NotOnThisPlatform=Αυτό το πρόγραμμα δεν μπορεί να εκτελεστεί σε %1.
OnlyOnThisPlatform=Αυτό το πρόγραμμα πρέπει να εκτελεστεί σε %1.
OnlyOnTheseArchitectures=Αυτό το πρόγραμμα μπορεί να εγκατασταθεί μόνο σε εκδόσεις των Windows σχεδιασμένες για τις εξής αρχιτεκτονικές επεξεργαστή:%n%n%1
WinVersionTooLowError=Αυτό το πρόγραμμα απαιτεί %1 έκδοση %2 ή νεότερη.
WinVersionTooHighError=Αυτό το πρόγραμμα δεν μπορεί να εγκατασταθεί σε %1 έκδοση %2 ή νεότερη.
AdminPrivilegesRequired=Πρέπει να είστε συνδεδεμένος ως διαχειριστής για να εγκαταστήσετε αυτό το πρόγραμμα.
PowerUserPrivilegesRequired=Πρέπει να είστε συνδεδεμένος ως διαχειριστής ή μέλος της ομάδας Power Users για να εγκαταστήσετε αυτό το πρόγραμμα.
SetupAppRunningError=Το πρόγραμμα εγκατάστασης εντόπισε ότι το %1 εκτελείται αυτήν τη στιγμή.%n%nΚλείστε όλες τις διεργασίες του τώρα και κάντε κλικ στο OK για συνέχεια ή στο Άκυρο για έξοδο.
UninstallAppRunningError=Το πρόγραμμα απεγκατάστασης εντόπισε ότι το %1 εκτελείται αυτήν τη στιγμή.%n%nΚλείστε όλες τις διεργασίες του τώρα και κάντε κλικ στο OK για συνέχεια ή στο Άκυρο για έξοδο.

; *** Startup questions
PrivilegesRequiredOverrideTitle=Επιλογή λειτουργίας εγκατάστασης
PrivilegesRequiredOverrideInstruction=Επιλέξτε λειτουργία εγκατάστασης
PrivilegesRequiredOverrideText1=Το %1 μπορεί να εγκατασταθεί για όλους τους χρήστες (απαιτεί δικαιώματα διαχειριστή) ή μόνο για εσάς.
PrivilegesRequiredOverrideText2=Το %1 μπορεί να εγκατασταθεί μόνο για εσάς ή για όλους τους χρήστες (απαιτεί δικαιώματα διαχειριστή).
PrivilegesRequiredOverrideAllUsers=Εγκατάσταση για &όλους τους χρήστες
PrivilegesRequiredOverrideAllUsersRecommended=Εγκατάσταση για &όλους τους χρήστες (συνιστάται)
PrivilegesRequiredOverrideCurrentUser=Εγκατάσταση μόνο για &εμένα
PrivilegesRequiredOverrideCurrentUserRecommended=Εγκατάσταση μόνο για &εμένα (συνιστάται)

; *** Misc. errors
ErrorCreatingDir=Αδυναμία δημιουργίας του φακέλου "%1"
ErrorTooManyFilesInDir=Αδυναμία δημιουργίας αρχείου στον φάκελο "%1" επειδή περιέχει πάρα πολλά αρχεία

; *** Setup common messages
ExitSetupTitle=Έξοδος από την εγκατάσταση
ExitSetupMessage=Η εγκατάσταση δεν ολοκληρώθηκε. Εάν βγείτε τώρα, το πρόγραμμα δεν θα εγκατασταθεί.%n%nΜπορείτε να εκτελέσετε ξανά την εγκατάσταση αργότερα για να την ολοκληρώσετε.%n%nΈξοδος από την εγκατάσταση;
AboutSetupMenuItem=&Σχετικά με την εγκατάσταση...
AboutSetupTitle=Σχετικά με την εγκατάσταση
AboutSetupMessage=%1 έκδοση %2%n%3%n%nΑρχική σελίδα %1:%n%4
AboutSetupNote=
TranslatorNote=

; *** Buttons
ButtonBack=< &Πίσω
ButtonNext=&Επόμενο >
ButtonInstall=&Εγκατάσταση
ButtonOK=OK
ButtonCancel=Άκυρο
ButtonYes=&Ναι
ButtonYesToAll=Ναι σε &όλα
ButtonNo=&Όχι
ButtonNoToAll=Ό&χι σε όλα
ButtonFinish=&Τέλος
ButtonBrowse=&Αναζήτηση...
ButtonWizardBrowse=Α&ναζήτηση...
ButtonNewFolder=&Νέος φάκελος

; *** "Select Language" dialog messages
SelectLanguageTitle=Επιλογή γλώσσας εγκατάστασης
SelectLanguageLabel=Επιλέξτε τη γλώσσα που θα χρησιμοποιηθεί κατά την εγκατάσταση.

; *** Common wizard text
ClickNext=Κάντε κλικ στο Επόμενο για συνέχεια ή στο Άκυρο για έξοδο από την εγκατάσταση.
BeveledLabel=
BrowseDialogTitle=Αναζήτηση φακέλου
BrowseDialogLabel=Επιλέξτε έναν φάκελο από την παρακάτω λίστα και κάντε κλικ στο OK.
NewFolderName=Νέος φάκελος

; *** "Welcome" wizard page
WelcomeLabel1=Καλώς ήρθατε στον Οδηγό εγκατάστασης του [name]
WelcomeLabel2=Θα εγκατασταθεί το [name/ver] στον υπολογιστή σας.%n%nΣυνιστάται να κλείσετε όλες τις άλλες εφαρμογές πριν συνεχίσετε.

; *** "Password" wizard page
WizardPassword=Κωδικός πρόσβασης
PasswordLabel1=Αυτή η εγκατάσταση προστατεύεται με κωδικό πρόσβασης.
PasswordLabel3=Εισαγάγετε τον κωδικό πρόσβασης και κάντε κλικ στο Επόμενο για συνέχεια. Γίνεται διάκριση πεζών/κεφαλαίων.
PasswordEditLabel=&Κωδικός πρόσβασης:
IncorrectPassword=Ο κωδικός πρόσβασης που εισαγάγατε δεν είναι σωστός. Προσπαθήστε ξανά.

; *** "License Agreement" wizard page
WizardLicense=Άδεια χρήσης
LicenseLabel=Διαβάστε τις παρακάτω σημαντικές πληροφορίες πριν συνεχίσετε.
LicenseLabel3=Διαβάστε την παρακάτω Άδεια χρήσης. Πρέπει να αποδεχτείτε τους όρους αυτής της συμφωνίας πριν συνεχίσετε την εγκατάσταση.
LicenseAccepted=&Αποδέχομαι τη συμφωνία
LicenseNotAccepted=&Δεν αποδέχομαι τη συμφωνία

; *** "Information" wizard pages
WizardInfoBefore=Πληροφορίες
InfoBeforeLabel=Διαβάστε τις παρακάτω σημαντικές πληροφορίες πριν συνεχίσετε.
InfoBeforeClickLabel=Όταν είστε έτοιμοι να συνεχίσετε την εγκατάσταση, κάντε κλικ στο Επόμενο.
WizardInfoAfter=Πληροφορίες
InfoAfterLabel=Διαβάστε τις παρακάτω σημαντικές πληροφορίες πριν συνεχίσετε.
InfoAfterClickLabel=Όταν είστε έτοιμοι να συνεχίσετε την εγκατάσταση, κάντε κλικ στο Επόμενο.

; *** "User Information" wizard page
WizardUserInfo=Πληροφορίες χρήστη
UserInfoDesc=Εισαγάγετε τα στοιχεία σας.
UserInfoName=&Όνομα χρήστη:
UserInfoOrg=&Οργανισμός:
UserInfoSerial=&Σειριακός αριθμός:
UserInfoNameRequired=Πρέπει να εισαγάγετε ένα όνομα.

; *** "Select Destination Location" wizard page
WizardSelectDir=Επιλογή τοποθεσίας προορισμού
SelectDirDesc=Πού πρέπει να εγκατασταθεί το [name];
SelectDirLabel3=Το πρόγραμμα εγκατάστασης θα εγκαταστήσει το [name] στον παρακάτω φάκελο.
SelectDirBrowseLabel=Για συνέχεια, κάντε κλικ στο Επόμενο. Για να επιλέξετε διαφορετικό φάκελο, κάντε κλικ στην Αναζήτηση.
DiskSpaceGBLabel=Απαιτείται τουλάχιστον [gb] GB ελεύθερος χώρος στον δίσκο.
DiskSpaceMBLabel=Απαιτείται τουλάχιστον [mb] MB ελεύθερος χώρος στον δίσκο.
CannotInstallToNetworkDrive=Δεν είναι δυνατή η εγκατάσταση σε μονάδα δικτύου.
CannotInstallToUNCPath=Δεν είναι δυνατή η εγκατάσταση σε διαδρομή UNC.
InvalidPath=Πρέπει να εισαγάγετε μια πλήρη διαδρομή με γράμμα μονάδας, για παράδειγμα:%n%nC:\App%n%nή μια διαδρομή UNC της μορφής:%n%n\\server\share
InvalidDrive=Η μονάδα δίσκου ή το στοιχείο δικτύου UNC που επιλέξατε δεν υπάρχει ή δεν είναι προσβάσιμο. Επιλέξτε κάποιο άλλο.
DiskSpaceWarningTitle=Ανεπαρκής χώρος στον δίσκο
DiskSpaceWarning=Η εγκατάσταση απαιτεί τουλάχιστον %1 KB ελεύθερου χώρου, αλλά η επιλεγμένη μονάδα διαθέτει μόνο %2 KB.%n%nΘέλετε να συνεχίσετε ούτως ή άλλως;
DirNameTooLong=Το όνομα του φακέλου ή η διαδρομή είναι πολύ μεγάλη.
InvalidDirName=Το όνομα του φακέλου δεν είναι έγκυρο.
BadDirName32=Τα ονόματα φακέλων δεν μπορούν να περιέχουν κανέναν από τους παρακάτω χαρακτήρες:%n%n%1
DirExistsTitle=Ο φάκελος υπάρχει ήδη
DirExists=Ο φάκελος:%n%n%1%n%nυπάρχει ήδη. Θέλετε να γίνει εγκατάσταση σε αυτόν τον φάκελο ούτως ή άλλως;
DirDoesntExistTitle=Ο φάκελος δεν υπάρχει
DirDoesntExist=Ο φάκελος:%n%n%1%n%nδεν υπάρχει. Θέλετε να δημιουργηθεί;

; *** "Select Components" wizard page
WizardSelectComponents=Επιλογή στοιχείων
SelectComponentsDesc=Ποια στοιχεία πρέπει να εγκατασταθούν;
SelectComponentsLabel2=Επιλέξτε τα στοιχεία που θέλετε να εγκαταστήσετε και αποεπιλέξτε όσα δεν θέλετε. Κάντε κλικ στο Επόμενο όταν είστε έτοιμοι.
FullInstallation=Πλήρης εγκατάσταση
CompactInstallation=Συνοπτική εγκατάσταση
CustomInstallation=Προσαρμοσμένη εγκατάσταση
NoUninstallWarningTitle=Τα στοιχεία υπάρχουν ήδη
NoUninstallWarning=Το πρόγραμμα εγκατάστασης εντόπισε ότι τα παρακάτω στοιχεία είναι ήδη εγκατεστημένα στον υπολογιστή σας:%n%n%1%n%nΗ αποεπιλογή αυτών των στοιχείων δεν θα τα απεγκαταστήσει.%n%nΘέλετε να συνεχίσετε ούτως ή άλλως;
ComponentSize1=%1 KB
ComponentSize2=%1 MB
ComponentsDiskSpaceGBLabel=Η τρέχουσα επιλογή απαιτεί τουλάχιστον [gb] GB χώρου στον δίσκο.
ComponentsDiskSpaceMBLabel=Η τρέχουσα επιλογή απαιτεί τουλάχιστον [mb] MB χώρου στον δίσκο.

; *** "Select Additional Tasks" wizard page
WizardSelectTasks=Επιλογή πρόσθετων εργασιών
SelectTasksDesc=Ποιες πρόσθετες εργασίες πρέπει να εκτελεστούν;
SelectTasksLabel2=Επιλέξτε τις πρόσθετες εργασίες που θέλετε να εκτελεστούν κατά την εγκατάσταση του [name] και κάντε κλικ στο Επόμενο.

; *** "Select Start Menu Folder" wizard page
WizardSelectProgramGroup=Επιλογή φακέλου μενού Έναρξη
SelectStartMenuFolderDesc=Πού πρέπει να τοποθετηθούν οι συντομεύσεις του προγράμματος;
SelectStartMenuFolderLabel3=Οι συντομεύσεις του προγράμματος θα δημιουργηθούν στον παρακάτω φάκελο του μενού Έναρξη.
SelectStartMenuFolderBrowseLabel=Για συνέχεια, κάντε κλικ στο Επόμενο. Για να επιλέξετε διαφορετικό φάκελο, κάντε κλικ στην Αναζήτηση.
MustEnterGroupName=Πρέπει να εισαγάγετε ένα όνομα φακέλου.
GroupNameTooLong=Το όνομα του φακέλου ή η διαδρομή είναι πολύ μεγάλη.
InvalidGroupName=Το όνομα του φακέλου δεν είναι έγκυρο.
BadGroupName=Το όνομα του φακέλου δεν μπορεί να περιέχει κανέναν από τους παρακάτω χαρακτήρες:%n%n%1
NoProgramGroupCheck2=&Να μη δημιουργηθεί φάκελος στο μενού Έναρξη

; *** "Ready to Install" wizard page
WizardReady=Έτοιμο για εγκατάσταση
ReadyLabel1=Το πρόγραμμα εγκατάστασης είναι έτοιμο να ξεκινήσει την εγκατάσταση του [name] στον υπολογιστή σας.
ReadyLabel2a=Κάντε κλικ στην Εγκατάσταση για να συνεχίσετε ή στο Πίσω για να ελέγξετε ή να αλλάξετε τις ρυθμίσεις.
ReadyLabel2b=Κάντε κλικ στην Εγκατάσταση για να συνεχίσετε.
ReadyMemoUserInfo=Πληροφορίες χρήστη:
ReadyMemoDir=Τοποθεσία προορισμού:
ReadyMemoType=Τύπος εγκατάστασης:
ReadyMemoComponents=Επιλεγμένα στοιχεία:
ReadyMemoGroup=Φάκελος μενού Έναρξη:
ReadyMemoTasks=Πρόσθετες εργασίες:

; *** TDownloadWizardPage wizard page and DownloadTemporaryFile
DownloadingLabel2=Λήψη αρχείων...
ButtonStopDownload=&Διακοπή λήψης
StopDownload=Είστε βέβαιοι ότι θέλετε να διακόψετε τη λήψη;
ErrorDownloadAborted=Η λήψη ακυρώθηκε
ErrorDownloadFailed=Η λήψη απέτυχε: %1 %2
ErrorDownloadSizeFailed=Η ανάκτηση μεγέθους απέτυχε: %1 %2
ErrorProgress=Μη έγκυρη πρόοδος: %1 από %2
ErrorFileSize=Μη έγκυρο μέγεθος αρχείου: αναμενόταν %1, βρέθηκε %2

; *** TExtractionWizardPage wizard page and ExtractArchive
ExtractingLabel=Εξαγωγή αρχείων...
ButtonStopExtraction=&Διακοπή εξαγωγής
StopExtraction=Είστε βέβαιοι ότι θέλετε να διακόψετε την εξαγωγή;
ErrorExtractionAborted=Η εξαγωγή ακυρώθηκε
ErrorExtractionFailed=Η εξαγωγή απέτυχε: %1

; *** Archive extraction failure details
ArchiveIncorrectPassword=Ο κωδικός πρόσβασης δεν είναι σωστός
ArchiveIsCorrupted=Το αρχείο είναι κατεστραμμένο
ArchiveUnsupportedFormat=Η μορφή αρχείου δεν υποστηρίζεται

; *** "Preparing to Install" wizard page
WizardPreparing=Προετοιμασία για εγκατάσταση
PreparingDesc=Το πρόγραμμα εγκατάστασης προετοιμάζεται να εγκαταστήσει το [name] στον υπολογιστή σας.
PreviousInstallNotCompleted=Η εγκατάσταση/κατάργηση προηγούμενου προγράμματος δεν ολοκληρώθηκε. Θα πρέπει να επανεκκινήσετε τον υπολογιστή σας για να ολοκληρωθεί.%n%nΜετά την επανεκκίνηση, εκτελέστε ξανά την εγκατάσταση του [name].
CannotContinue=Η εγκατάσταση δεν μπορεί να συνεχιστεί. Κάντε κλικ στο Άκυρο για έξοδο.
ApplicationsFound=Οι παρακάτω εφαρμογές χρησιμοποιούν αρχεία που πρέπει να ενημερωθούν. Συνιστάται να επιτρέψετε την αυτόματη διακοπή τους.
ApplicationsFound2=Οι παρακάτω εφαρμογές χρησιμοποιούν αρχεία που πρέπει να ενημερωθούν. Συνιστάται να επιτρέψετε την αυτόματη διακοπή τους. Μετά την ολοκλήρωση της εγκατάστασης, θα γίνει προσπάθεια επανεκκίνησής τους.
CloseApplications=&Αυτόματο κλείσιμο των εφαρμογών
DontCloseApplications=&Να μην κλείσουν οι εφαρμογές
ErrorCloseApplications=Δεν ήταν δυνατό το αυτόματο κλείσιμο όλων των εφαρμογών. Συνιστάται να τις κλείσετε πριν συνεχίσετε.
PrepareToInstallNeedsRestart=Η εγκατάσταση πρέπει να επανεκκινήσει τον υπολογιστή σας. Μετά την επανεκκίνηση, εκτελέστε ξανά την εγκατάσταση του [name].%n%nΘέλετε να γίνει επανεκκίνηση τώρα;

; *** "Installing" wizard page
WizardInstalling=Εγκατάσταση
InstallingLabel=Περιμένετε όσο εγκαθίσταται το [name] στον υπολογιστή σας.

; *** "Setup Completed" wizard page
FinishedHeadingLabel=Ολοκλήρωση του Οδηγού εγκατάστασης του [name]
FinishedLabelNoIcons=Η εγκατάσταση του [name] στον υπολογιστή σας ολοκληρώθηκε.
FinishedLabel=Η εγκατάσταση του [name] στον υπολογιστή σας ολοκληρώθηκε. Μπορείτε να εκκινήσετε την εφαρμογή επιλέγοντας τις εγκατεστημένες συντομεύσεις.
ClickFinish=Κάντε κλικ στο Τέλος για έξοδο από την εγκατάσταση.
FinishedRestartLabel=Για την ολοκλήρωση της εγκατάστασης του [name] απαιτείται επανεκκίνηση του υπολογιστή σας. Θέλετε να γίνει επανεκκίνηση τώρα;
FinishedRestartMessage=Για την ολοκλήρωση της εγκατάστασης του [name] απαιτείται επανεκκίνηση του υπολογιστή σας.%n%nΘέλετε να γίνει επανεκκίνηση τώρα;
ShowReadmeCheck=Ναι, θέλω να δω το αρχείο README
YesRadio=&Ναι, επανεκκίνηση του υπολογιστή τώρα
NoRadio=&Όχι, θα επανεκκινήσω τον υπολογιστή αργότερα
RunEntryExec=Εκτέλεση %1
RunEntryShellExec=Προβολή %1

; *** "Setup Needs the Next Disk" stuff
ChangeDiskTitle=Απαιτείται ο επόμενος δίσκος
SelectDiskLabel2=Εισαγάγετε τον δίσκο %1 και κάντε κλικ στο OK.%n%nΕάν τα αρχεία βρίσκονται σε διαφορετικό φάκελο από τον εμφανιζόμενο, εισαγάγετε τη σωστή διαδρομή ή κάντε κλικ στην Αναζήτηση.
PathLabel=&Διαδρομή:
FileNotInDir2=Το αρχείο "%1" δεν βρέθηκε στον φάκελο "%2". Εισαγάγετε τον σωστό δίσκο ή επιλέξτε άλλο φάκελο.
SelectDirectoryLabel=Καθορίστε τη θέση του επόμενου δίσκου.

; *** Installation phase messages
SetupAborted=Η εγκατάσταση δεν ολοκληρώθηκε.%n%nΔιορθώστε το πρόβλημα και εκτελέστε ξανά την εγκατάσταση.
AbortRetryIgnoreSelectAction=Επιλογή ενέργειας
AbortRetryIgnoreRetry=&Προσπάθεια ξανά
AbortRetryIgnoreIgnore=&Αγνόηση του σφάλματος και συνέχεια
AbortRetryIgnoreCancel=Ακύρωση εγκατάστασης
RetryCancelSelectAction=Επιλογή ενέργειας
RetryCancelRetry=&Προσπάθεια ξανά
RetryCancelCancel=Άκυρο

; *** Installation status messages
StatusClosingApplications=Κλείσιμο εφαρμογών...
StatusCreateDirs=Δημιουργία φακέλων...
StatusExtractFiles=Εξαγωγή αρχείων...
StatusDownloadFiles=Λήψη αρχείων...
StatusCreateIcons=Δημιουργία συντομεύσεων...
StatusCreateIniEntries=Δημιουργία καταχωρήσεων INI...
StatusCreateRegistryEntries=Δημιουργία καταχωρήσεων μητρώου...
StatusRegisterFiles=Καταχώρηση αρχείων...
StatusSavingUninstall=Αποθήκευση πληροφοριών απεγκατάστασης...
StatusRunProgram=Ολοκλήρωση εγκατάστασης...
StatusRestartingApplications=Επανεκκίνηση εφαρμογών...
StatusRollback=Αναίρεση αλλαγών...

; *** Misc. errors
ErrorInternal2=Εσωτερικό σφάλμα: %1
ErrorFunctionFailedNoCode=%1 απέτυχε
ErrorFunctionFailed=%1 απέτυχε; κωδικός %2
ErrorFunctionFailedWithMessage=%1 απέτυχε; κωδικός %2.%n%3
ErrorExecutingProgram=Αδυναμία εκτέλεσης αρχείου:%n%1

; *** Registry errors
ErrorRegOpenKey=Σφάλμα ανοίγματος κλειδιού μητρώου:%n%1\%2
ErrorRegCreateKey=Σφάλμα δημιουργίας κλειδιού μητρώου:%n%1\%2
ErrorRegWriteKey=Σφάλμα εγγραφής στο κλειδί μητρώου:%n%1\%2

; *** INI errors
ErrorIniEntry=Σφάλμα δημιουργίας καταχώρησης INI στο αρχείο "%1".

; *** File copying errors
FileAbortRetryIgnoreSkipNotRecommended=&Παράλειψη αυτού του αρχείου (δεν συνιστάται)
FileAbortRetryIgnoreIgnoreNotRecommended=&Αγνόηση του σφάλματος και συνέχεια (δεν συνιστάται)
SourceIsCorrupted=Το αρχείο προέλευσης είναι κατεστραμμένο
SourceDoesntExist=Το αρχείο προέλευσης "%1" δεν υπάρχει
SourceVerificationFailed=Η επαλήθευση του αρχείου προέλευσης απέτυχε: %1
VerificationSignatureDoesntExist=Το αρχείο υπογραφής "%1" δεν υπάρχει
VerificationSignatureInvalid=Το αρχείο υπογραφής "%1" δεν είναι έγκυρο
VerificationKeyNotFound=Το αρχείο υπογραφής "%1" χρησιμοποιεί άγνωστο κλειδί
VerificationFileNameIncorrect=Το όνομα του αρχείου δεν είναι σωστό
VerificationFileTagIncorrect=Η ετικέτα του αρχείου δεν είναι σωστή
VerificationFileSizeIncorrect=Το μέγεθος του αρχείου δεν είναι σωστό
VerificationFileHashIncorrect=Ο κατακερματισμός του αρχείου δεν είναι σωστός
ExistingFileReadOnly2=Το υπάρχον αρχείο δεν μπορεί να αντικατασταθεί επειδή είναι μόνο για ανάγνωση.
ExistingFileReadOnlyRetry=&Κατάργηση ιδιότητας μόνο για ανάγνωση και προσπάθεια ξανά
ExistingFileReadOnlyKeepExisting=&Διατήρηση του υπάρχοντος αρχείου
ErrorReadingExistingDest=Παρουσιάστηκε σφάλμα κατά την ανάγνωση του υπάρχοντος αρχείου:
FileExistsSelectAction=Επιλογή ενέργειας
FileExists2=Το αρχείο υπάρχει ήδη.
FileExistsOverwriteExisting=&Αντικατάσταση του υπάρχοντος αρχείου
FileExistsKeepExisting=&Διατήρηση του υπάρχοντος αρχείου
FileExistsOverwriteOrKeepAll=&Εφαρμογή και για τις επόμενες διενέξεις
ExistingFileNewerSelectAction=Επιλογή ενέργειας
ExistingFileNewer2=Το υπάρχον αρχείο είναι νεότερο από αυτό που επιχειρείται να εγκατασταθεί.
ExistingFileNewerOverwriteExisting=&Αντικατάσταση του υπάρχοντος αρχείου
ExistingFileNewerKeepExisting=&Διατήρηση του υπάρχοντος αρχείου (συνιστάται)
ExistingFileNewerOverwriteOrKeepAll=&Εφαρμογή και για τις επόμενες διενέξεις
ErrorChangingAttr=Παρουσιάστηκε σφάλμα κατά την αλλαγή των ιδιοτήτων του υπάρχοντος αρχείου:
ErrorCreatingTemp=Παρουσιάστηκε σφάλμα κατά τη δημιουργία αρχείου στον φάκελο προορισμού:
ErrorReadingSource=Παρουσιάστηκε σφάλμα κατά την ανάγνωση του αρχείου προέλευσης:
ErrorCopying=Παρουσιάστηκε σφάλμα κατά την αντιγραφή αρχείου:
ErrorDownloading=Παρουσιάστηκε σφάλμα κατά τη λήψη αρχείου:
ErrorExtracting=Παρουσιάστηκε σφάλμα κατά την εξαγωγή αρχείου:
ErrorReplacingExistingFile=Παρουσιάστηκε σφάλμα κατά την αντικατάσταση του υπάρχοντος αρχείου:
ErrorRestartReplace=Η RestartReplace απέτυχε:
ErrorRenamingTemp=Παρουσιάστηκε σφάλμα κατά τη μετονομασία αρχείου στον φάκελο προορισμού:
ErrorRegisterServer=Αδυναμία καταχώρησης DLL/OCX: %1
ErrorRegSvr32Failed=Η RegSvr32 απέτυχε με κωδικό εξόδου %1
ErrorRegisterTypeLib=Αδυναμία καταχώρησης βιβλιοθήκης τύπων: %1

; *** Uninstall display name markings
UninstallDisplayNameMark=%1 (%2)
UninstallDisplayNameMarks=%1 (%2, %3)
UninstallDisplayNameMark32Bit=32-bit
UninstallDisplayNameMark64Bit=64-bit
UninstallDisplayNameMarkAllUsers=Όλοι οι χρήστες
UninstallDisplayNameMarkCurrentUser=Τρέχων χρήστης

; *** Post-installation errors
ErrorOpeningReadme=Παρουσιάστηκε σφάλμα κατά το άνοιγμα του αρχείου README.
ErrorRestartingComputer=Δεν ήταν δυνατή η επανεκκίνηση του υπολογιστή. Κάντε το χειροκίνητα.

; *** Uninstaller messages
UninstallNotFound=Το αρχείο "%1" δεν υπάρχει. Αδυναμία απεγκατάστασης.
UninstallOpenError=Αδυναμία ανοίγματος του αρχείου "%1". Αδυναμία απεγκατάστασης
UninstallUnsupportedVer=Το αρχείο καταγραφής απεγκατάστασης "%1" είναι σε μορφή μη αναγνωρίσιμη από αυτήν την έκδοση απεγκατάστασης. Αδυναμία απεγκατάστασης
UninstallUnknownEntry=Εντοπίστηκε άγνωστη καταχώρηση (%1) στο αρχείο καταγραφής απεγκατάστασης
ConfirmUninstall=Είστε βέβαιοι ότι θέλετε να καταργήσετε πλήρως το %1 και όλα τα στοιχεία του;
UninstallOnlyOnWin64=Αυτή η εγκατάσταση μπορεί να απεγκατασταθεί μόνο σε Windows 64-bit.
OnlyAdminCanUninstall=Αυτή η εγκατάσταση μπορεί να απεγκατασταθεί μόνο από χρήστη με δικαιώματα διαχειριστή.
UninstallStatusLabel=Περιμένετε όσο καταργείται το %1 από τον υπολογιστή σας.
UninstalledAll=%1 καταργήθηκε επιτυχώς από τον υπολογιστή σας.
UninstalledMost=%1 απεγκατάσταση ολοκληρώθηκε.%n%nΟρισμένα στοιχεία δεν ήταν δυνατό να καταργηθούν. Μπορείτε να τα καταργήσετε χειροκίνητα.
UninstalledAndNeedsRestart=Για την ολοκλήρωση της απεγκατάστασης του %1, πρέπει να επανεκκινήσετε τον υπολογιστή σας.%n%nΘέλετε να γίνει επανεκκίνηση τώρα;
UninstallDataCorrupted=Το αρχείο "%1" είναι κατεστραμμένο. Αδυναμία απεγκατάστασης

; *** Uninstallation phase messages
ConfirmDeleteSharedFileTitle=Κατάργηση κοινόχρηστου αρχείου;
ConfirmDeleteSharedFile2=Το σύστημα υποδεικνύει ότι το παρακάτω κοινόχρηστο αρχείο δεν χρησιμοποιείται πλέον από κανένα πρόγραμμα. Θέλετε να καταργηθεί;%n%nΕάν κάποια προγράμματα εξακολουθούν να το χρησιμοποιούν και καταργηθεί, ενδέχεται να μην λειτουργούν σωστά. Εάν δεν είστε βέβαιοι, επιλέξτε Όχι. Η διατήρησή του δεν προκαλεί κανένα πρόβλημα.
SharedFileNameLabel=Όνομα αρχείου:
SharedFileLocationLabel=Τοποθεσία:
WizardUninstalling=Κατάσταση απεγκατάστασης
StatusUninstalling=Απεγκατάσταση %1...

; *** Shutdown block reasons
ShutdownBlockReasonInstallingApp=Εγκατάσταση %1.
ShutdownBlockReasonUninstallingApp=Απεγκατάσταση %1.

[CustomMessages]
NameAndVersion=%1 έκδοση %2
AdditionalIcons=Πρόσθετες συντομεύσεις:
CreateDesktopIcon=Δημιουργία συντόμευσης στην &επιφάνεια εργασίας
CreateQuickLaunchIcon=Δημιουργία συντόμευσης στη &Γρήγορη εκκίνηση
ProgramOnTheWeb=Το %1 στον ιστό
UninstallProgram=Απεγκατάσταση του %1
LaunchProgram=Εκκίνηση του %1
AssocFileExtension=&Συσχέτιση του %1 με την επέκταση αρχείου %2
AssocingFileExtension=Συσχέτιση του %1 με την επέκταση αρχείου %2...
AutoStartProgramGroupDescription=Εκκίνηση:
AutoStartProgram=Αυτόματη εκκίνηση του %1
AddonHostProgramNotFound=Το %1 δεν βρέθηκε στον φάκελο που επιλέξατε.%n%nΘέλετε να συνεχίσετε ούτως ή άλλως;
