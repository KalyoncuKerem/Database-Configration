import { Routes } from '@angular/router';
import { Component, NgModule } from '@angular/core';
import { HomeComponent } from './pages/home.component/home.component';
import { SecondaryComponent } from './pages/secondary.component/secondary.component';
export const routes: Routes = [
    {path: '' , component:HomeComponent},

    {path: 'secondary' , component:SecondaryComponent}

];
