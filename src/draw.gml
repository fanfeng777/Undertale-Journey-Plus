if (global.jp_mode || global.jp_ticks > 0 || global.jp_hold)
{
    var jpW = display_get_gui_width();
    var jpH = display_get_gui_height();
    var jpS = min(jpW / 320,jpH / 240);
    var jpL = floor((jpW - jpS * 320) / 2);
    var jpT = floor((jpH - jpS * 240) / 2);
    var jpE = global.jp_en;
    var jpInk = draw_get_color();
    var jpA = draw_get_alpha();
    draw_set_halign(0);
    draw_set_valign(0);
    draw_set_alpha(1);
    draw_set_font(fnt_maintext);
    var jpMint = make_color_rgb(102,232,212);
    var jpGold = make_color_rgb(255,223,93);
    var jpDim = make_color_rgb(161,174,193);
    if (global.jp_mode)
    {
        var jpM = global.jp_mode;
        var jpIndex = global.jp_sel;
        var jpChosen = jpIndex;
        var jpTitle = "JOURNEY +";
        var jpShort = jpE ? string_delete("~SETTINGS",1,1) : "旅程设置";
        var jpHelp = jpE ? "Left / Right   Adjust" : "上下选择    左右调整";
        var jpHelp2 = global.jp_bind[global.jp_keys];
        var jpRows = 6;
        var jpLabel, jpValue;
        if (jpM == 4)
        {
            jpShort = jpE ? "CONTROLS" : "按键说明";
            jpRows = 0;
            jpHelp = jpE ? "Z / [A]  Settings    X / [B]  Close" : "Z / [A]  打开设置     X / [B]  关闭";
            jpHelp2 = jpE ? "Arrows / D-pad / Left stick" : "方向键 / 十字键 / 左摇杆  选择";
        }
        else if (jpM == 1)
        {
            jpLabel[0] = jpE ? "Run speed" : "快走速度";
            jpLabel[1] = jpE ? "Auto dialogue" : "自动对话";
            jpLabel[2] = jpE ? "Reading time" : "停留时间";
            jpLabel[3] = jpE ? "Fast dialogue" : "快放速度";
            jpLabel[4] = jpE ? "Key set" : "键盘方案";
            jpLabel[5] = jpE ? "Language" : "语言";
            jpValue[0] = string(global.jp_mult[global.jp_speed]) + "x";
            jpValue[1] = global.jp_auto ? (jpE ? "ON" : "开") : (jpE ? "OFF" : "关");
            jpValue[2] = jpE ? "Normal" : "普通";
            if (global.jp_wait == 0) jpValue[2] = jpE ? "Short" : "短";
            if (global.jp_wait == 2) jpValue[2] = jpE ? "Long" : "长";
            jpValue[3] = string(global.jp_gain[global.jp_rate]) + "x";
            jpValue[4] = global.jp_keys ? (jpE ? "Alternate" : "备用") : (jpE ? "Default" : "默认");
            jpValue[5] = jpE ? "English" : "中文";
            if (!global.jp_has_zh) jpValue[5] = "English only";
            jpHelp2 = jpE ? "X / [B]  Controls   F6 / MENU  Exit" : "X / [B]  按键说明    F6 / MENU  关闭";
        }
        else if (jpM == 2)
        {
            jpShort = jpE ? "TRAVEL" : "存档点传送";
            jpHelp = jpE ? "Z / [A]  Select   X / [B]  Back" : "Z / [A]  选择    X / [B]  返回";
            var jpStart = floor(jpIndex / 6) * 6;
            jpRows = min(6,global.jp_count - jpStart);
            jpChosen -= jpStart;
            jpHelp2 = (jpE ? "Left / Right   " : "左右翻页   ") + string(1 + floor(jpIndex / 6)) + " / " + string(max(1,ceil(global.jp_count / 6)));
            for (var jpQ = 0; jpQ < jpRows; jpQ++)
            {
                var jpNum = global.jp_list[jpStart + jpQ];
                jpLabel[jpQ] = jpE ? global.jp_eng[jpNum] : global.jp_zh[jpNum];
            }
            if (jpRows == 0)
            {
                jpRows = 1;
                jpChosen = -1;
                jpLabel[0] = jpE ? "No other stops yet" : "还没有其他可用的存档点";
                jpHelp2 = jpE ? "Visit a new save point." : "到达新的存档点后解锁";
            }
        }
        else
        {
            jpShort = jpE ? string_delete("~CONFIRM",1,1) : "确认传送";
            jpHelp = jpE ? "Z / [A]  Travel   X / [B]  Back" : "Z / [A]  传送    X / [B]  返回";
            jpHelp2 = jpE ? "Travel does not save." : "传送不会自动存档";
            jpRows = 3;
            jpChosen = 2;
            var jpTarget = global.jp_list[jpIndex];
            jpLabel[0] = jpE ? "Travel to this stop?" : "要前往这个存档点吗？";
            jpLabel[1] = "";
            jpLabel[2] = jpE ? global.jp_eng[jpTarget] : global.jp_zh[jpTarget];
        }
        // @RECT(13,9,307,231,c_white,0)
        // @RECT(15,11,305,229,c_black,0)
        // @TEXT(26,17,jpTitle,jpGold,1)
        // @TEXT(294-string_width(jpShort),17,jpShort,jpMint,1)
        // @RECT(25,39,295,39,jpDim,0)
        if (jpM == 4)
        {
            var jpKeys, jpPad;
            var jpAltKeys = global.jp_keys;
            var jpAction = jpE ? string_delete("~Action",1,1) : "功能";
            var jpKeyboard = jpE ? "Keyboard" : "键盘";
            var jpGamepad = jpE ? "Xbox" : "手柄";
            var jpPadColor = global.jp_device ? jpMint : jpDim;
            // @TEXT(29,44,jpAction,jpDim,1)
            // @TEXT(144,44,jpKeyboard,jpDim,1)
            // @TEXT(263-string_width(jpGamepad)/2,44,jpGamepad,jpPadColor,1)
            jpLabel[0] = jpE ? "Walk / Run" : "快走切换";
            jpLabel[1] = jpE ? "Mod menu" : "本菜单";
            jpLabel[2] = jpE ? "Travel" : "存档点传送";
            jpLabel[3] = jpE ? "Auto text" : "自动对话";
            jpLabel[4] = jpE ? "Fast (hold)" : "快放 (按住)";
            jpKeys[0] = jpAltKeys ? "R / F5" : "Shift / F5";
            jpKeys[1] = "F6";
            jpKeys[2] = jpAltKeys ? "G / F7" : "T / F7";
            jpKeys[3] = jpAltKeys ? "V / F8" : "A / F8";
            jpKeys[4] = jpAltKeys ? "Q / F9" : "Ctrl / F9";
            jpPad[0] = "LB";
            jpPad[1] = string_delete("~MENU",1,1);
            jpPad[2] = "VIEW";
            jpPad[3] = "X";
            jpPad[4] = "RB";
            var jpShade = make_color_rgb(21,25,33);
            var jpBlue = make_color_rgb(122,183,255);
            for (var jpLine = 0; jpLine < 5; jpLine++)
            {
                var jpYY = 67 + jpLine * 24;
                var jpButton = jpPad[jpLine];
                var jpButtonColor = jpLine == 3 ? jpBlue : jpMint;
                if ((jpLine mod 2) == 0)
                {
                    // @RECT(23,jpYY-2,297,jpYY+17,jpShade,0)
                }
                // @TEXT(29,jpYY,jpLabel[jpLine],c_white,1)
                // @TEXT(144,jpYY,jpKeys[jpLine],jpGold,1)
                // @RECT(238,jpYY-1,288,jpYY+16,jpButtonColor,1)
                // @TEXT(263-string_width(jpButton)/2,jpYY,jpButton,jpButtonColor,1)
            }
        }
        for (var jpRow = 0; jpRow < jpRows; jpRow++)
        {
            var jpY = 47 + jpRow * 23;
            var jpColor = c_white;
            if (jpRow == jpChosen)
            {
                jpColor = jpGold;
                var jpBar = make_color_rgb(46,40,21);
                // @RECT(23,jpY-2,297,jpY+17,jpBar,0)
                // @TEXT(26,jpY,">",jpColor,1)
            }
            // @TEXT(40,jpY,jpLabel[jpRow],jpColor,1)
            if (jpM == 1)
            {
                var jpVal = jpValue[jpRow];
                // @TEXT(290-string_width(jpVal),jpY,jpVal,jpColor,1)
            }
        }
        // @RECT(25,187,295,187,jpDim,0)
        var jpScale1 = min(1,266 / max(1,string_width(jpHelp)));
        var jpScale2 = min(1,266 / max(1,string_width(jpHelp2)));
        // @TEXT(27,191,jpHelp,jpMint,jpScale1)
        // @TEXT(27,210,jpHelp2,jpDim,jpScale2)
    }
    else
    {
        var jpMsg = global.jp_notice;
        var jpBy = 7;
        if (global.jp_hold)
        {
            if (global.jp_ticks <= 0) jpMsg = global.jp_fast ? (jpE ? "FAST" : "快放") : (jpE ? "AUTO" : "自动");
            jpBy = 110;
        }
        var jpWidth = min(294,string_width(jpMsg) + 12);
        draw_set_alpha(0.88);
        // @RECT(313-jpWidth,jpBy,313,jpBy+19,c_black,0)
        draw_set_alpha(1);
        // @TEXT(319-jpWidth,jpBy+1,jpMsg,jpMint,1)
    }
    draw_set_color(jpInk);
    draw_set_alpha(jpA);
}
