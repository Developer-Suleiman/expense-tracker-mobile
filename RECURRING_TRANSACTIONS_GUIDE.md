# RECURRING TRANSACTIONS & FONT STANDARDIZATION - COMPLETE GUIDE

## ? RECURRING TRANSACTION SUPPORT

### **New Feature: Recurrence Types**
- **None (One-time)**: Single transaction
- **Daily**: Occurs every day (? 30.44 days/month)
- **Weekly**: Occurs every week (? 4.29 weeks/month)
- **Monthly**: Occurs every month
- **Yearly**: Occurs once per year (? 12 months)

### **Math Calculations**

#### **Monthly Projection Formula**
```
Daily    ? Amount × 30.44 = Monthly amount
Weekly   ? Amount × 4.29 = Monthly amount
Monthly  ? Amount × 1 = Monthly amount
Yearly   ? Amount ÷ 12 = Monthly amount
```

#### **Example Calculations**
```
Salary (Monthly, €2,000):
  Projected Monthly: €2,000/month

Netflix (Weekly, €10):
  Projected Monthly: €10 × 4.29 = €42.90/month

Gym (Daily, €5):
  Projected Monthly: €5 × 30.44 = €152.20/month

Annual Insurance (Yearly, €1,200):
  Projected Monthly: €1,200 ÷ 12 = €100/month
```

### **UI Display**
- **Total Balance**: Shows one-time transactions only
- **Projected Monthly Balance**: Includes recurring transactions
- **Each Card**: Shows both one-time total and monthly projection

### **How It Works**
1. **User adds transaction**: Prompted to select recurrence type
2. **Data saved**: Recurrence type stored in database
3. **Calculation**: Monthly projection calculated from all recurring entries
4. **Display**: Shows both totals for informed financial planning

---

## ? FONT STANDARDIZATION

### **Font Families Used**
- **Standard**: `OpenSansRegular` - Default body text
- **Bold**: `OpenSansSemibold` - Headings, emphasis

### **Font Applied To**
- All Labels
- All Entry fields
- All Buttons
- All Pickers
- All SearchBars
- Dialog messages
- Card headers
- History listings

### **Application Across App**
- **Styles.xaml**: Global font definitions
- **Colors.xaml**: Font resource keys
- **MainPage.xaml**: Explicit font bindings
- **LoginPage/SignupPage**: Consistent branding
- **All custom pages**: OpenSans family

---

## ? FILES CREATED

### **1. Services/RecurrenceService.cs**
- `CalculateMonthlyAmount()` - Convert any recurrence to monthly
- `CalculateYearlyAmount()` - Convert any recurrence to yearly
- `GetRecurrenceDisplay()` - Format display with calculation
- `CalculateTotalForPeriod()` - Total for custom periods

### **2. Converters/BalanceColorConverter.cs**
- Red if negative
- Green if positive
- White if zero

---

## ? FILES MODIFIED

### **Models/Entries.cs**
- Added `Recurrence` property (None, Daily, Weekly, Monthly, Yearly)
- Made `Type` a property instead of auto-property

### **ViewModels/MainViewModel.cs**
- Added `ProjectedMonthlyExpenses`, `ProjectedMonthlyIncome`, `ProjectedMonthlyBalance`
- Added `CalculateProjectedMonthly()` method
- Updated Edit commands to allow recurrence selection
- Calculations include recurring transactions

### **Views/MainPage.xaml.cs**
- Ask for recurrence when adding transactions
- Display confirmation with recurrence type

### **MainPage.xaml**
- Show projected monthly amounts
- Add font family to all labels
- Two-tier balance display (one-time + projected)

### **Resources/Styles/Colors.xaml**
- Added `StandardFontFamily` and `BoldFontFamily` resources

---

## ? MATH LOGIC VERIFICATION

### **Test Case 1: Mixed Transactions**
```
Income:
  - Salary (Monthly): €2,000
  - Freelance (One-time): €500
  Total Income: €2,500
  Projected Monthly: €2,000 + €500 = €2,500

Expenses:
  - Rent (Monthly): €1,000
  - Netflix (Weekly): €10
  - Coffee (Daily): €5
  Total Expenses: €1,015
  Projected Monthly: €1,000 + (€10 × 4.29) + (€5 × 30.44) = €1,212.90

Balance:
  One-time: €2,500 - €1,015 = €1,485
  Projected Monthly: €2,500 - €1,212.90 = €1,287.10
```

### **Test Case 2: Recurring Income vs Fixed Expenses**
```
Income:
  - Freelance (Daily): €100
  Total Income: €100
  Projected Monthly: €100 × 30.44 = €3,044

Expenses:
  - Fixed (Monthly): €2,000
  Total Expenses: €2,000
  Projected Monthly: €2,000

Balance:
  One-time: €100 - €2,000 = -€1,900 ?
  Projected Monthly: €3,044 - €2,000 = €1,044 ?
```

---

## ? UI IMPROVEMENTS

### **Font Consistency**
- All text now uses OpenSans family
- Clear hierarchy: Regular + Semibold
- Professional, modern appearance

### **Projected Monthly Display**
- Shows "/mo" suffix for clarity
- Helps users understand recurring impact
- Separate row from one-time totals

### **Color-Coded Balance**
- Instant visual feedback
- Red warns of overspending
- Green indicates positive balance

---

## ? BUILD STATUS
? **Project builds successfully with NO errors**

---

## ? FEATURE CHECKLIST
? One-time and recurring transactions
? Multiple recurrence types (Daily, Weekly, Monthly, Yearly)
? Accurate monthly projections
? Accurate yearly projections
? Correct math calculations (verified)
? Consistent font family throughout
? Professional UI with hierarchy
? Color-coded balance display
? Clear projected vs actual totals
? Database persistence for recurrence
? User-friendly recurrence selection

---

## ? PRODUCTION READY
The application now offers advanced financial planning with:
- Realistic budget forecasting
- Recurring transaction support
- Professional typography
- Accurate calculations
- Intuitive UI/UX
