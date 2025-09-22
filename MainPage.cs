<?xml version="1.0" encoding="utf-8" ?>
<Application xmlns="http://xamarin.com/schemas/2014/forms"
 xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
 x:Class="LanterninhaVerde.App">
 
 <Application.Resources>
 <Style x:Key="lbl" TargetType="Label">
 <Setter Property="HorizontalOptions" Value="Center"/>
 <Setter Property="VerticalOptions" Value="Center"/>
 <Setter Property="HorizontalTextAlignment" Value="Center"/>
 </Style>
 <Style x:Key="lbl_titulo" TargetType="Label"
 BasedOn="{StaticResource lbl}">
 <Setter Property="FontSize" Value="40"/>
 <Setter Property="TextColor" Value="Green"/>
 </Style>
 <Style x:Key="lbl_textoClaro" TargetType="Label"
 BasedOn="{StaticResource lbl}">
 <Setter Property="FontSize" Value="24"/>
 <Setter Property="TextColor" Value="White"/>
 </Style>
 <Style x:Key="lbl_textoColorido" TargetType="Label"
 BasedOn="{StaticResource lbl}">
 <Setter Property="FontSize" Value="24"/>
 <Setter Property="TextColor" Value="YellowGreen"/>
 </Style>
 <Style x:Key="lbl_textoCinza" TargetType="Label"
 BasedOn="{StaticResource lbl}">
 <Setter Property="FontSize" Value="20"/>
 <Setter Property="TextColor" Value="Silver"/>
 </Style>
 </Application.Resources>
</Application>
<?xml version="1.0" encoding="utf-8" ?>
<ContentPage xmlns="http://xamarin.com/schemas/2014/forms"
 xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
 x:Class="LanterninhaVerde.MainPage"
 BackgroundColor="Black"
>
 <ScrollView>
 
 <StackLayout>
 
 <Image Source="logan.png"></Image>
 <Grid ColumnDefinitions="*,*"
 RowDefinitions="90,*,*,*,*,*,*,*,12">
 <Label Grid.Row="0"
 Grid.ColumnSpan="3"
Text="Lanterna"
Style="{StaticResource lbl_textoCinza}">
 </Label>
 <ImageButton x:Name="BtnAnel"
 Source="desligado"
 Clicked="BtnAnel_Clicked"
 Grid.Row="1"
 Grid.Column="1"
 HorizontalOptions="Center"
 CornerRadius="56"
 BackgroundColor="Transparent"
 WidthRequest="500"
 HeightRequest="99">
 </ImageButton>
 <Label Grid.Row="2"
 Grid.ColumnSpan="3"
 Text="Informação do Anel :"
 Style="{StaticResource lbl_titulo}">
 </Label>
 <Label Grid.Row="3"
 Grid.Column="0"
 Text="Carga Restante"
 Style="{StaticResource lbl_textoColorido}">
 </Label>
 <Label Grid.Row="3"
 Grid.Column="1"
Text="..."
x:Name="lblCargaRestante"
 Style="{StaticResource lbl_textoClaro}">
 </Label>
 <Label Grid.Row="4"
 Grid.Column="0"
Text="Status da Bateria"
Style="{StaticResource lbl_textoColorido}">
 </Label>
 <Label Grid.Row="4"
 Grid.Column="1"
Text="..."
x:Name="lblStatus"
 Style="{StaticResource lbl_textoClaro}">
 </Label>
 <Label Grid.Row="5"
 Grid.Column="0"
Text="Fonte Bateria"
Style="{StaticResource lbl_textoColorido}">
 </Label>
 <Label Grid.Row="5"
 Grid.Column="1"
Text="..."
x:Name="lblFonteCarregamento"
 Style="{StaticResource lbl_textoClaro}">
 </Label>
 <Label Grid.Row="6"
 Grid.Column="2"
 x:Name="lblBateriaFraca"
 Style="{StaticResource lbl_textoClaro}"
 HorizontalOptions="Center"
 TextColor="Red">
 </Label>
 </Grid>
 </StackLayout>
 </ScrollView>
</ContentPage
