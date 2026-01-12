import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';

//启动程序
bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
