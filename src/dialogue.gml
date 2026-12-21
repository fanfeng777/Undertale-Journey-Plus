if (!variable_instance_exists(id, "jp_page"))
{
    jp_page = -1;
    jp_age = 0;
}
if (jp_page != stringno || (halt != 1 && halt != 2))
{
    jp_page = stringno;
    jp_age = 0;
}
if (global.jp_hold && (object_index == OBJ_WRITER || object_index == OBJ_NOMSCWRITER) && !instance_exists(obj_choicer) && dfy == 0 && !control_check_pressed(0))
{
    if (halt == 1 || halt == 2)
    {
        jp_age += 1;
        var jpDelay = global.jp_time[global.jp_wait] + min(35, floor(string_length(originalstring) / 3));
        if (global.jp_fast) jpDelay = 2;
        if (jp_age >= jpDelay)
        {
            jp_age = 0;
            event_user(0);
            exit;
        }
    }
}
else jp_age = 0;
